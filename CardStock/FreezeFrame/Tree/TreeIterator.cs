using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.Evaluation;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Stage;

namespace CardStock.FreezeFrame.Tree;

public class TreeIterator
{
    private readonly GameTree _tree;
    private readonly Stack<Queue<FlowNode>> _iterStack;
    private HashSet<FlowNode> _iteratingSet;

    public RecycleVariables variables;
    public readonly Logger? script;
    public readonly CardGame game;
    public readonly Experiment exp;
    private readonly GameContext context;
    public readonly Random random;
    public int totalChoices;

    public CardGame Game => game;
    public Logger? Script => script;
    public Experiment Exp => exp;
    public int TotalChoices => totalChoices;
    public GameTree Tree => _tree;

    public TreeIterator(GameTree tree, CardGame game, string fileName, Experiment exp, bool fresh = true)
    {
        _tree = tree;
        this.random = game.random;
        this.game = game;
        this.exp = exp;
        _iterStack = new Stack<Queue<FlowNode>>();
        _iteratingSet = [];
        variables = new RecycleVariables();


        context = new GameContext(this);

        if (!fresh)
        {
            return;
        }

        if (exp.Logging)
        {
            script = new Logger(fileName, exp);
        }

        Debug.WriteLine("Processing declarations.");
        _tree.Declare.Declare(context);

        Debug.WriteLine("Setting up game.");
        _tree.PlayerSetup?.GetAction(context).Execute();
        var data = _tree.Setup.GetActions(context).ExecuteAll();
        script?.WriteToJSON(data);

        game.OptimizeCardSource();
        game.ReindexCards();

        _iterStack.Push(new Queue<FlowNode>(_tree.TopLevel));
    }

    public TreeIterator Clone(CardGame newgame)
    {
        var ret = new TreeIterator(_tree, newgame, "clone", exp, false)
        {
            _iteratingSet = [.. _iteratingSet],
            variables = variables.Clone(newgame),
        };

        foreach (var queue in _iterStack.Reverse())
        {
            ret._iterStack.Push(new Queue<FlowNode>(queue));
        }

        return ret;
    }

    private FlowNode CurrentNode()
    {
        return _iterStack.Peek().Peek();
    }

    public void PopCurrentNode()
    {
        _iterStack.Peek().Dequeue();
        if (_iterStack.Peek().Count == 0)
        {
            _iterStack.Pop();
        }
    }

    public bool AdvanceToChoice()
    {
        int count = 0;
        while (_iterStack.Count != 0 && !ProcessSubStage())
        {
            count++;
            if (count > GameThreadPool.LOOPLIMIT)
            {
                Console.WriteLine("Game stuck in loop");
                throw new Exception();
            }
        }

        return _iterStack.Count == 0;
    }

    public int ProcessChoice()
    {
        (var allOptions, var allData) = BuildOptions();

        if (allOptions.Count == 0)
        {
            Console.WriteLine("NO Choice Available");
            throw new InvalidOperationException();
        }

        int choice = game.PlayerMakeChoice(allOptions.Count, allData, game.CurrentPlayer().idx);
        var data = allOptions[choice].ExecuteAll();
        script?.WriteToJSON(data);
        PopCurrentNode();
        totalChoices++;
        return choice;
    }

    public int ProcessDirection()
    {
        return Tree.ScoreMultiplier;
    }

    public (List<GameActionCollection> collection, List<string> allData) BuildOptions()
    {
        if (CurrentNode() is not ChoiceFlowNode choice)
        {
            Console.WriteLine("Not a choice, why are we in BuildOptions???");
            throw new Exception();
        }

        var (options, data) = choice.Block.BuildOptions(context);

        script?.WriteToJSON(new Dictionary<string, object>(1)
        {
            ["choice"] = new Dictionary<string, object>(2)
            {
                ["player"] = game.CurrentPlayer().idx + 1,
                ["choices"] = data,
            }
        });

        return (options, []);
    }

    public int[] ProcessScore()
    {
        var results = new int[game.players.Length];

        game.PushPlayer();
        game.CurrentPlayer().SetMember(0);

        var r = new List<Dictionary<string, object>>();

        for (int i = 0; i < results.Length; i++)
        {
            var score = _tree.Score.GetInt(context);

            r.Add(new Dictionary<string, object>(2)
            {
                ["player"] = "p" + (i + 1),
                ["score"] = score,
            });

            results[i] = score;
            game.CurrentPlayer().Next();
        }

        game.PopPlayer();

        script?.WriteToJSON(new Dictionary<string, object>(1)
        {
            ["results"] = r
        },
            "]}"
        );

        return results;
    }

    private bool ProcessSubStage()
    {
        switch (CurrentNode())
        {
            case ChoiceFlowNode:
                return true;

            case StageFlowNode stage:
                if (ProcessStage(stage))
                {
                    _iteratingSet.Add(stage);
                }
                break;

            case MultiactionFlowNode multi:
                PopCurrentNode();
                multi.Node.RunMultiaction(context);
                break;

            case SkipFlowNode:
                PopCurrentNode();
                break;

            case UnsupportedFlowNode unsupported:
                Console.WriteLine(unsupported.Message);
                throw new NotSupportedException();
        }

        return false;
    }

    private bool ProcessStage(StageFlowNode stage)
    {
        if (stage.End is null)
        {
            throw new Exception("node has no end!");
        }

        bool running = _iteratingSet.Contains(stage);

        if (!running)
        {
            switch (stage.Kind)
            {
                case FlowKind.Player: game.PushPlayer(); break;
                case FlowKind.Team: game.PushTeam(); break;
            }
        }

        if (!stage.End.GetBoolean(context))
        {
            _iterStack.Push(new Queue<FlowNode>(stage.Children));

            if (running)
            {
                switch (stage.Kind)
                {
                    case FlowKind.Player:
                        game.CurrentPlayer().Next();
                        LogCycle(game.CurrentPlayer().CurrentName());

                        break;
                    case FlowKind.Team:
                        game.CurrentTeam().Next();
                        LogCycle(game.CurrentTeam().CurrentName());

                        break;
                }
            }

            return true;
        }

        PopCurrentNode();

        if (running)
        {
            _iteratingSet.Remove(stage);

            switch (stage.Kind)
            {
                case FlowKind.Player: game.PopPlayer(); break;
                case FlowKind.Team: game.PopTeam(); break;
            }
        }

        return false;
    }

    private void LogCycle(string who)
    {
        script?.WriteToJSON(new Dictionary<string, object>(3)
        {
            ["action"] = "cycle",
            ["type"] = "now",
            ["who"] = who,
        });
    }

    public override bool Equals(object? obj)
    {
        if (obj is not TreeIterator other)
        {
            Console.WriteLine("obj as TreeIterator is null"); return false;
        }

        if (other._tree != _tree)
        {
            Console.WriteLine("game trees not equal"); return false;
        }

        if (!other.variables.Equals(variables))
        {
            Console.WriteLine("variables not equal"); return false;
        }

        if (!other.game.Equals(game))
        {
            Console.WriteLine("Games not equal"); return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
