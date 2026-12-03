using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;

namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanWhoEqNode(OwnerNode<Owner> left, OwnerNode<Owner> right) : BooleanNode
{
    private readonly OwnerNode<Owner> _left = left;
    private readonly OwnerNode<Owner> _right = right;

    public bool GetBoolean(GameContext context)
    {
        return _left.GetWho(context).Equals(_right.GetWho(context));
    }
}