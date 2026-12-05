using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Game;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CycleNextActionNode(OwnerNode<Owner> owner) : ActionSupplierNode
{
    private readonly OwnerNode<Owner> _owner = owner;

    public GameAction GetAction(GameContext context)
    {
        int id = _owner.GetWho(context).id;

        return new PlayerNextAction(
            context.Game().CurrentPlayer(), id, context.Script()
        );
    }
}