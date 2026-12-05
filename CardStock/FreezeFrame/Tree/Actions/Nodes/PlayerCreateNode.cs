using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class PlayerCreateNode(IntNode node) : ActionSupplierNode
{
    private readonly IntNode _node = node;
    public GameAction GetAction(GameContext context)
    {
        return new PlayerCreateAction(
            context, _node.GetInt(context), context.Script()
        );
    }
}