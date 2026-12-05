using Antlr4.Runtime;
using System.Text.RegularExpressions;
using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.Players;
using CardStock.FreezeFrame;
using CardStock.FreezeFrame.Tree;
using System.Runtime;

namespace CardStock.Evaluation
{
    public partial class GameSimulator()
    {

        public static Experiment exp;
        private RecycleParser.GameContext tree;
        private GameTree gameTree;

        public const ImperfectLevel imperfectLevel = ImperfectLevel.TAKEN;

        public void LoadGame()
        {

            Debug.AutoFlush = true;

            string fileName = "games/" + exp.Game + exp.PlayerCount + ".rcy";

            Console.WriteLine("name: " + fileName);

            this.tree = ParseGame(fileName);

            gameTree = new(this.tree);

            DotVisualization.DOTMakerTop(tree, "output/" + exp.Game + "/" + exp.PlayerCount + "/parsetree");
        }

        public async Task<bool> RunExperiment()
        {
            GameThreadPool pool = new(
                exp.NumGames, Environment.ProcessorCount, exp, tree
            );

            await pool.Start();

            return true;
        }

        public static RecycleParser.GameContext ParseGame(string fileName)
        {
            var file = File.ReadAllText(fileName);
            file = MyRegex().Replace(file, "\n");

            AntlrInputStream stream = new(file);
            ITokenSource lexer = new RecycleLexer(stream);
            ITokenStream tokens = new CommonTokenStream(lexer);

            var parser = new RecycleParser(tokens)
            {
                BuildParseTree = true
            };
            var game = parser.game();

            if (parser.NumberOfSyntaxErrors > 0)
            {
                Console.WriteLine($"{fileName} has {parser.NumberOfSyntaxErrors} syntax error(s)");
            }

            return game;
        }

        [GeneratedRegex("(;;)(.*?)(\n)")]
        private static partial Regex MyRegex();
    }
}
