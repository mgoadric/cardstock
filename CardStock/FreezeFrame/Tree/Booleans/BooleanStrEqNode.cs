using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanStrEqNode(StringNode left, StringNode right) : BooleanNode
{
    private readonly StringNode _left = left;
    private readonly StringNode _right = right;

    public bool GetBoolean(GameContext context)
    {
        return _left.GetString(context).Equals(_right.GetString(context));
    }
}