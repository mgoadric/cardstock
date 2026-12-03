namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanAndNode(BooleanNode[] nodes) : BooleanNode
{
    private readonly BooleanNode[] _nodes = nodes;
    public bool GetBoolean(GameContext context)
    {
        bool flag = true;

        foreach (var node in _nodes)
        {
            flag &= node.GetBoolean(context);
            if (!flag) return false;
        }

        return true;
    }
}