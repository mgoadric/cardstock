namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanNotNode(BooleanNode node) : BooleanNode
{
    private readonly BooleanNode _node = node;
    public bool GetBoolean(GameContext context)
    {
        return !_node.GetBoolean(context);
    }
}