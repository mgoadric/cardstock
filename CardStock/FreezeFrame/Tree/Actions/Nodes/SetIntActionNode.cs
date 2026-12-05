using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class SetIntActionNode(IntStorageNode storage, IntNode node) : ActionSupplierNode
{
    private readonly IntStorageNode _storage = storage;
    private readonly IntNode _node = node;

    public GameAction GetAction(GameContext context)
    {
        var bin = _storage.GetStorage(context);
        var setValue = _node.GetInt(context);

        return new SetAction<int>(bin.Storage, bin.Key, setValue, context.Script());
    }
}