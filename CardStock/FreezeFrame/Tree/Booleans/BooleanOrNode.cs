namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanOrNode(BooleanNode[] nodes) : BooleanNode
{
    private readonly BooleanNode[] _nodes = nodes;

    public bool GetBoolean(GameContext context)
    {
        bool flag = false;

        foreach (var node in _nodes)
        {
            flag |= node.GetBoolean(context);
            if (flag) return true;
        }

        return false;
    }
}