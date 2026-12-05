using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Aggregation.Aggregates;

public class BooleanProviderNode(BooleanNode node) : ObjectProviderNode<bool>
{
    private readonly BooleanNode _node = node;

    public bool Process(GameContext context)
    {
        return _node.GetBoolean(context);
    }
}