using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanCardEqNode(CardLocNode left, CardLocNode right) : BooleanNode
{
    private readonly CardLocNode _left = left;
    private readonly CardLocNode _right = right;
    public bool GetBoolean(GameContext context)
    {
        return _left.CardLoc(context).Equals(_right.CardLoc(context));
    }
}