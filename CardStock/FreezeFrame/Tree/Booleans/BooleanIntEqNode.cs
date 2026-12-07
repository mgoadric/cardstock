using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanIntEqNode(IntNode left, IntNode right) : BooleanNode
{
    private readonly IntNode _left = left;
    private readonly IntNode _right = right;

    public bool GetBoolean(GameContext context)
    {
        return _left.GetInt(context) == _right.GetInt(context);
    }
}