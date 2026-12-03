using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions;

public class MultiActionSupplierNode(List<ActionSupplierNode> nodes) : MultiGameActionNode
{
    private readonly List<ActionSupplierNode> _nodes = nodes;

    public GameActionCollection GetActions(GameContext context)
    {
        GameActionCollection collection = new();

        foreach (var supplier in _nodes)
        {
            collection.Add(supplier.GetAction(context));
        }

        return collection;
    }
}