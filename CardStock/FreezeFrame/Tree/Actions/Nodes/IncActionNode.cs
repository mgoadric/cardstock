using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class IncActionNode(IntStorageNode storage, IntNode amount) : ActionSupplierNode
{
    private readonly IntStorageNode _storage = storage;
    private readonly IntNode _amount = amount;

    public GameAction GetAction(GameContext context)
    {
        var bin = _storage.GetStorage(context);
        var delta = _amount.GetInt(context);
        var value = bin.Get();

        return new SetAction<int>(bin.Storage, bin.Key, value + delta, context.Script());
    }
}