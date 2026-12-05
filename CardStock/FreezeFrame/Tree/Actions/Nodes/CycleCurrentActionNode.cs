using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Game;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CycleCurrentActionNode(OwnerNode<Owner> owner) : ActionSupplierNode
{
    private readonly OwnerNode<Owner> _owner = owner;

    public GameAction GetAction(GameContext context)
    {
        var id = _owner.GetWho(context).id;

        return new PlayerNowAction(id, context.Game(), context.Script());
    }
}