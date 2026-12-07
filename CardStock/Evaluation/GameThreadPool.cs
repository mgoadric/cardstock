using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;
using CardStock.CardEngine;
using CardStock.FreezeFrame;
using CardStock.FreezeFrame.Tree;
using CardStock.Players;

namespace CardStock.Evaluation;

public class GameThreadPool
{
    public const int MAXPLAYERS = 9; // This makes some things easier to store as arrays.
    public const int CHOICELIMIT = 500; // The upper bound on the number of moves in a game before it is called.
    public const int LOOPLIMIT = 200; // The upper bound on the number of actions without a choice interrupting

    private readonly int _experimentCount, _threadCount;
    private readonly Experiment _experiment;
    private readonly GameTree _tree;
    private readonly string _path;
    private readonly Channel<Tuple<int, TreeIterator>> _channel;
    private readonly Random _random;
    private readonly DataCollectorManager _dc;

    // data
    private double totalTime = 0;
    private int completed = 0;
    private readonly object _lock = new();

    public GameThreadPool(int experimentCount, int threadCount, Experiment experiment, RecycleParser.GameContext tree)
    {
        _experimentCount = experimentCount;
        _threadCount = threadCount;
        _experiment = experiment;
        _tree = new GameTree(tree);
        _path = "output/" + _experiment.Game + "/" + _experiment.PlayerCount + "/" + _experiment.PlayerAbv() + "/simulation/";
        _random = new Random((int)experiment.Seed);
        Console.WriteLine("seed is " + experiment.Seed);
        _dc = new DataCollectorManager(_experiment);

        _channel = Channel.CreateUnbounded<Tuple<int, TreeIterator>>();
    }

    public async Task Start()
    {
        Console.WriteLine("Ensuring Directories...");
        FileInfo file = new(_path);
        DirectoryInfo? directoryInfo = file.Directory;
        directoryInfo?.Create();

        Logger.Start();
        Console.WriteLine("Seeding games...");

        for (int i = 0; i < _experimentCount; i++)
        {
            var gamePlay = CreateGame(i);
            await _channel.Writer.WriteAsync(new(i, gamePlay));
        }

        _channel.Writer.Complete();

        Console.WriteLine("Seeded games!");

        Task[] tasks = new Task[_threadCount];

        Stopwatch stopwatch = new();
        stopwatch.Start();

        long allocatedBefore = GC.GetTotalAllocatedBytes(true);

        for (int i = 0; i < _threadCount; i++)
        {
            tasks[i] = Task.Factory.StartNew(
                () =>
                {
                    while (_channel.Reader.TryRead(out var item))
                    {
                        try
                        {
                            ProcessGame(item);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine($"Game {item.Item1} failed: {e}");
                        }
                    }
                },
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            );
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("Finalizing Writing...");
        _dc.Write();
        Logger.Finish();
        Console.WriteLine("Finished Writing!");

        stopwatch.Stop();

        long allocatedAfter = GC.GetTotalAllocatedBytes(false);
        double megabytesAllocated = (allocatedAfter - allocatedBefore) / (1024 * 1024);
        double totalTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine("Took " + totalTime + "ms");
        Console.WriteLine("Allocation Count: " + megabytesAllocated + "MB");
        Console.WriteLine("Allocation Rate: " + (megabytesAllocated / (totalTime / 1000)) + "MB/s");
        Console.WriteLine("Amount of pointers needed: " + CardLocReference.itemsTotal);
        Console.WriteLine("Explored " + PIPMCPlayer.explored + " choices");
        Console.WriteLine("But only saw " + PIPMCPlayer.choicesTotal + " in total");
        Console.WriteLine("Explored ratio: " + ((double)PIPMCPlayer.explored / PIPMCPlayer.choicesTotal));
    }

    private TreeIterator CreateGame(int index)
    {
        CardGame game = new(_experiment, new Random(_random.Next()));
        var gamePlay = new TreeIterator(_tree, game, _path + (index + 1), _experiment);
        var dc = _dc.GetCollector(index);

        for (int j = 0; j < game.players.Length; j++)
        {
            Perspective perspective = new(j, gamePlay);

            if (j < _experiment.Players.Count)
            {
                game.players[j].decision = _experiment.Players[j].AI(perspective, dc);
            }
            else
            {
                game.players[j].decision = PlayerType.RANDOM.AI(perspective, dc);
            }
        }

        return gamePlay;
    }

    private void ProcessGame(Tuple<int, TreeIterator> iterator)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        int i = iterator.Item1;
        var gamePlay = iterator.Item2;
        Debug.WriteLine($"Starting game {i + 1} with seed ({gamePlay.random.Next()})");

        while (!gamePlay.AdvanceToChoice())
        {
            gamePlay.ProcessChoice();

            if (gamePlay.totalChoices > CHOICELIMIT)
            {
                Console.WriteLine("Game " + (i + 1) + " Choices not processed (probably infinite loop)");
                break;
            }
        }

        var results = gamePlay.ProcessScore();
        var mult = gamePlay.ProcessDirection();
        stopwatch.Stop();

        var dc = _dc.GetCollector(i);

        dc.FinishGameStatistics(results, mult, stopwatch.Elapsed.TotalMilliseconds);

        gamePlay.script?.WriteMovementFile();
        gamePlay.script?.Close();

        Debug.WriteLine("Finished game " + (i + 1));

        lock (_lock)
        {
            totalTime += stopwatch.Elapsed.TotalMilliseconds;
            completed += 1;

            double averageMs = (totalTime / completed);

            Console.WriteLine($"Finished {completed} games. Last game took {FormatDuration(stopwatch.Elapsed.TotalMilliseconds)}");
            Console.WriteLine($"Average Time: {FormatDuration(averageMs):0.0}");
            Console.WriteLine($"Estimated time until complete: {FormatDuration(averageMs * (_experimentCount - completed) / _threadCount)}");
        }
    }

    public static string FormatDuration(double ms)
    {
        var ts = TimeSpan.FromMilliseconds(ms);

        if (ts.TotalSeconds < 1)
            return $"{ts.TotalMilliseconds:0}ms";

        if (ts.TotalMinutes < 1)
            return $"{ts.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture)}s";

        var parts = new List<string>(4);
        if (ts.Days > 0) parts.Add($"{ts.Days}d");
        if (ts.Hours > 0) parts.Add($"{ts.Hours}h");
        if (ts.Minutes > 0) parts.Add($"{ts.Minutes}m");
        if (ts.Seconds > 0) parts.Add($"{ts.Seconds}s");

        return string.Join(" ", parts);
    }
}