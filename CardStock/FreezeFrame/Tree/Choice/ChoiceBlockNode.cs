using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Choice;

public class ChoiceBlockNode(IReadOnlyList<ChoiceNode> condacts) : IGameNode
{
    private readonly IReadOnlyList<ChoiceNode> _condacts = condacts;

    public (List<GameActionCollection> options, List<List<Dictionary<string, object>>> data) BuildOptions(GameContext context)
    {
        var allOptions = new List<GameActionCollection>(16);
        var allData = new List<List<Dictionary<string, object>>>(16);

        foreach (var condact in _condacts)
        {
            var (gacs, data) = RecurseDo(context, condact);
            if (gacs.Count > 0)
            {
                allOptions.AddRange(gacs);
                allData.AddRange(data);
            }
        }

        return (allOptions, allData);
    }

    private static (List<GameActionCollection>, List<List<Dictionary<string, object>>>) RecurseDo(GameContext context, ChoiceNode root)
    {
        var all = new List<GameActionCollection>();
        var allData = new List<List<Dictionary<string, object>>>();
        var state = new ChoiceState(root);

        while (state.Pending.Count != 0)
        {
            state.Current = state.Pending.Pop();

            while (state.Current.Count != 0)
            {
                var frame = state.Current.Pop();

                if (frame.Node is not null)
                {
                    frame.Node.Expand(context, state);
                }
                else if (frame.Item is not null)
                {
                    context.PutVariable(frame.Variable!, frame.Item);
                }
                else
                {
                    context.RemoveVariable(frame.Variable!);
                }
            }

            var coll = new GameActionCollection();

            foreach (var act in state.Actions.ToArray())
            {
                if (act is not LoopAction)
                {
                    coll.Add(act);
                }
            }

            if (state.Data.Count > 0 && context.Script() is not null)
            {
                var td = state.Data.ToList();
                td.Reverse();
                allData.Add(td);
            }

            while (state.Actions.Count > 0 && state.Actions.Peek() is not LoopAction)
            {
                state.Actions.Pop().Undo();
                state.Data.Pop();
            }

            if (coll.Count > 0)
            {
                coll.Reverse();
                all.Add(coll);
            }

            var currentLevel = 0;
            if (state.Actions.Count > 0)
            {
                if (state.Actions.Pop() is LoopAction loop)
                {
                    currentLevel = loop.level;
                    context.RemoveVariable(loop.var);
                }
                else
                {
                    Console.WriteLine("Expected a loop action here!!!");
                    throw new NotImplementedException();
                }
            }

            // unwind
            bool unwinding = true;
            while (unwinding)
            {
                while (state.Actions.Count > 0 && state.Actions.Peek() is not LoopAction)
                {
                    state.Actions.Pop().Undo();
                }

                if (state.Actions.Count > 0)
                {
                    var loop = (LoopAction)state.Actions.Peek();
                    if (loop.level == currentLevel)
                    {
                        context.PutVariable(loop.var, loop.item);
                        unwinding = false;
                    }
                    else
                    {
                        state.Actions.Pop();
                        currentLevel = loop.level;
                    }
                }
                else
                {
                    unwinding = false;
                }
            }
        }

        return (all, allData);
    }
}
