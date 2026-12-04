using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Actions;

namespace CardStock.FreezeFrame.Tree.Choice;

public class ActionChoiceNode(MultiGameActionNode action) : ChoiceNode
{
    private readonly MultiGameActionNode _action = action;

    public GameActionCollection GetActions(GameContext context) => _action.GetActions(context);

    public void Expand(GameContext context, ChoiceState state)
    {
        foreach (var action in _action.GetActions(context))
        {
            state.Actions.Push(action);
            state.Data.Push(action.Execute(true));
        }
    }

    public void RunCondact(GameContext context)
    {
        var data = _action.GetActions(context).ExecuteAll();
        context.Script()?.WriteToJSON(data);
    }

    public List<GameActionCollection> RunMultiaction(GameContext context)
    {
        throw new NotSupportedException("An action is not a multiaction.");
    }
}
