using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions;

public class JoinMultiActionsNode(List<MultiGameActionNode> nodes) : MultiGameActionNode
{
    private readonly List<MultiGameActionNode> _nodes = nodes;

    public GameActionCollection GetActions(GameContext context)
    {
        GameActionCollection collection = new();

        foreach (var node in _nodes)
        {
            collection.AddRange(node.GetActions(context));
        }

        return collection;
    }
}