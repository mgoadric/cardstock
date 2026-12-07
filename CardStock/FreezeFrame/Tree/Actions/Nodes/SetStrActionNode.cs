using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Storage;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class SetStrActionNode(StringStorageNode storage, StringNode node) : ActionSupplierNode
{
    private readonly StringStorageNode _storage = storage;
    private readonly StringNode _node = node;

    public GameAction GetAction(GameContext context)
    {
        var bin = _storage.GetStorage(context);
        var setValue = _node.GetString(context);

        return new SetAction<string>(bin.Storage, bin.Key, setValue, context.Script());
    }
}