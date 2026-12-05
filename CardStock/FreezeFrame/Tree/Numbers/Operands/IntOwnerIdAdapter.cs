using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntOwnerIdAdapter(OwnerNode<Owner> owner) : IntNode
{
    private readonly OwnerNode<Owner> _owner = owner;

    public int GetInt(GameContext context)
    {
        return _owner.GetWho(context).id + 1;
    }
}