using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Actions;

public class RepeatActionNode(IntNode node, MultiGameActionNode action) : MultiGameActionNode
{
    private readonly IntNode _node = node;
    private readonly MultiGameActionNode _action = action;

    public GameActionCollection GetActions(GameContext context)
    {
        int index = _node.GetInt(context);
        GameActionCollection collection = new();

        for (int i = 0; i < index; i++)
        {
            collection.AddRange(_action.GetActions(context));
        }

        return collection;
    }
}