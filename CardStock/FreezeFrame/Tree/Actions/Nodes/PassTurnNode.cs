using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class PassTurnNode : ActionSupplierNode
{
    public GameAction GetAction(GameContext context)
    {
        return new PassAction(context.Script());
    }
}