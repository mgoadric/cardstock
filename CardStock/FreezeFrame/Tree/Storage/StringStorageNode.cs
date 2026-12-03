using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Storage;

public class StringStorageNode(OwnerNode<Owner> owner, StringNode key) : StorageNode<string>, StringNode
{
    private readonly OwnerNode<Owner> _owner = owner;
    private readonly StringNode _key = key;

    public StorageReference<string> GetStorage(GameContext context)
    {
        var who = _owner.GetWho(context);

        return new(who.stringBins, _key.GetString(context));
    }

    public string GetString(GameContext context)
    {
        return GetStorage(context).Get();
    }
}