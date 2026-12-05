using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;
using CardStock.CardEngine;
using CardStock.FreezeFrame;
using CardStock.FreezeFrame.Tree;
using CardStock.Players;

namespace CardStock.Evaluation;

public class MultiGameThreadPool
{
    public class GameData(string name, Experiment exp, GameTree tree)
    {
        public readonly string Name = name;
        public readonly Experiment Exp = exp;
        public readonly GameTree Tree = tree;
        public readonly string Path = "output/" + exp.Game + "/" + exp.PlayerCount + "/" + exp.PlayerAbv() + "/simulation/";
        public readonly DataCollectorManager _dc = new(exp);
        public readonly Random Random = new((int)exp.Seed);
        public int Completed;
    }

    private readonly int _experimentCount, _threadCount;
    private readonly Dictionary<string, GameData> _sets = [];
    private readonly List<(string Name, string Error)> _loadFailures = [];
    private readonly Channel<(GameData Set, int Run, TreeIterator Game)> _channel;

    private double totalTime = 0;
    private int completed = 0;
    private int totalGames = 0;
    private readonly object _lock = new();

    public MultiGameThreadPool(int experimentCount, int threadCount, List<string> games, Experiment experiment) : this(experimentCount, threadCount, games.Select(g => (g, experiment.PlayerCount)).ToList(), experiment)
    {
    }

    public MultiGameThreadPool(int experimentCount, int threadCount, List<(string Game, int PlayerCount)> games, Experiment experiment)
    {
        _experimentCount = experimentCount;
        _threadCount = threadCount;
        Console.WriteLine("seed is " + experiment.Seed);

        GameSimulator.exp = experiment;

        foreach (var (game, playerCount) in games)
        {
            var exp = experiment with { Game = game, PlayerCount = playerCount, NumGames = experimentCount };
            string name = exp.Game + exp.PlayerCount;
            string fileName = "games/" + name + ".rcy";

            try
            {
                var tree = new GameTree(GameSimulator.ParseGame(fileName));
                _sets[name] = new GameData(name, exp, tree);

                Console.WriteLine("Parsed " + fileName);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to load {fileName}!");
                Console.WriteLine(e);
            }
        }

        _channel = Channel.CreateUnbounded<(GameData, int, TreeIterator)>();
    }

    public async Task Start()
    {
        Console.WriteLine("Ensuring Directories...");

        foreach (var (_, value) in _sets)
        {
            new FileInfo(value.Path).Directory?.Create();
        }

        Logger.Start();
        Console.WriteLine("Seeding games...");

        foreach (var (_, value) in _sets)
        {
            for (int i = 0; i < _experimentCount; i++)
            {
                TreeIterator gamePlay;

                try
                {
                    gamePlay = CreateGame(value, i);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Failed to setup {value.Name}!");
                    Console.WriteLine(e);

                    continue;
                }

                totalGames++;

                await _channel.Writer.WriteAsync((value, i, gamePlay));
            }
        }

        _channel.Writer.Complete();

        Console.WriteLine($"Seeded {totalGames} games across {_sets.Count} game files!");

        Task[] tasks = new Task[_threadCount];

        Stopwatch stopwatch = new();
        stopwatch.Start();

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
                            Console.WriteLine($"{item.Set.Name} game {item.Run + 1} failed: {e}");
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

        foreach (var (key, value) in _sets)
        {
            try
            {
                value._dc.Write();
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to write data collection!");
            }
        }

        Logger.Finish();
        Console.WriteLine("Finished Writing!");

        stopwatch.Stop();
        Console.WriteLine("Took " + GameThreadPool.FormatDuration(stopwatch.Elapsed.TotalMilliseconds));
    }

    private TreeIterator CreateGame(GameData data, int index)
    {
        CardGame game = new(data.Exp, new Random(data.Random.Next()));

        var gamePlay = new TreeIterator(data.Tree, game, data.Path + (index + 1), data.Exp);

        var dc = data._dc.GetCollector(index);

        for (int j = 0; j < game.players.Length; j++)
        {
            Perspective perspective = new(j, gamePlay);

            if (j < data.Exp.Players.Count)
            {
                game.players[j].decision = data.Exp.Players[j].AI(perspective, dc);
            }
            else
            {
                game.players[j].decision = PlayerType.RANDOM.AI(perspective, dc);
            }
        }

        return gamePlay;
    }

    private void ProcessGame((GameData Data, int Run, TreeIterator Game) item)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        var (data, i, gamePlay) = item;

        int startSeed = gamePlay.random.Next();
        Debug.WriteLine($"Starting {data.Name} game {i + 1} with seed ({startSeed})");

        while (!gamePlay.AdvanceToChoice())
        {
            gamePlay.ProcessChoice();

            if (gamePlay.totalChoices > GameThreadPool.CHOICELIMIT)
            {
                Console.WriteLine("Failed total choice limit.");
                break;
            }
        }

        var results = gamePlay.ProcessScore();
        var mult = gamePlay.ProcessDirection();
        stopwatch.Stop();

        data._dc.GetCollector(i).FinishGameStatistics(results, mult, stopwatch.Elapsed.TotalMilliseconds);

        gamePlay.script?.WriteMovementFile();
        gamePlay.script?.Close();

        Interlocked.Increment(ref data.Completed);

        lock (_lock)
        {
            totalTime += stopwatch.Elapsed.TotalMilliseconds;
            completed += 1;

            double averageMs = totalTime / completed;

            Console.WriteLine($"Finished {completed}/{totalGames} games ({data.Name} #{i + 1} took {GameThreadPool.FormatDuration(stopwatch.Elapsed.TotalMilliseconds)}).");
        }
    }
}
