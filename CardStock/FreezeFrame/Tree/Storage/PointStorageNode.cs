using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Storage;

public class PointStorageNode : StorageNode<PointTable>
{
    private readonly OwnerNode<Owner> _owner;
    private readonly StringNode _key;
    public PointStorageNode(OwnerNode<Owner> owner, StringNode key)
    {
        this._owner = owner;
        this._key = key;
    }

    public StorageReference<PointTable> GetStorage(GameContext context)
    {
        var who = _owner.GetWho(context);

        return new StorageReference<PointTable>(who.pointBins, _key.GetString(context));
    }
}