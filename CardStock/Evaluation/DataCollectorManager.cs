namespace CardStock.Evaluation;

public class DataCollectorManager
{
    private readonly Dictionary<string, StreamWriter> dataFiles = [];
    private readonly List<DataCollector> collectors;
    private readonly Experiment exp;
    public DataCollectorManager(Experiment experiment)
    {
        exp = experiment;
        collectors = new List<DataCollector>(experiment.NumGames);

        for (int i = 0; i < experiment.NumGames; i++)
        {
            collectors.Add(new DataCollector(experiment, i));
        }
    }

    private void CSVOutput(string file, params object[] values)
    {
        dataFiles[file].WriteLine(string.Join(",", values));
    }


    public void Write()
    {
        string ai = exp.PlayerAbv();
        string path = string.Join("/", ["output", exp.Game, exp.PlayerCount, ai]) + "/";
        List<String> fileStrings = ["lead", "choice", "results", "spread"];

        FileInfo _file = new(path);
        DirectoryInfo? directoryInfo = _file.Directory;
        directoryInfo?.Create(); // If the directory already exists, this method does nothing.

        foreach (string f in fileStrings)
        {
            dataFiles[f] = new(path + f + ".csv");
        }

        CSVOutput("lead", "game", "numPlayers", "ai", "imperfect", "samples", "tests", "run", "move", "recorder", "player", "score", "rank", "rankestimate");
        CSVOutput("choice", "game", "numPlayers", "ai", "imperfect", "samples", "tests", "run", "move", "player", "choices", "choice", "time");
        CSVOutput("results", "game", "numPlayers", "ai", "imperfect", "samples", "tests", "run", "player", "score", "rank", "time");
        CSVOutput("spread", "game", "numPlayers", "ai", "imperfect", "samples", "tests", "run", "pmove", "player", "spread");

        foreach (var collector in collectors)
        {
            collector.RecordGameStatistics(dataFiles);
        }

        foreach (StreamWriter file in dataFiles.Values)
        {
            file.Close();
        }
    }

    public DataCollector GetCollector(int index)
    {
        return collectors[index];
    }
}