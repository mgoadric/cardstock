using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardSubLocationNode(CCType visibility, OwnerNode<Owner> owner, StringNode key, IntNode index) : CardLocNode
{
    private readonly CCType _visibility = visibility;
    private readonly OwnerNode<Owner> _owner = owner;
    private readonly StringNode _key = key;
    private readonly IntNode _index = index;

    public CardSubLocationNode(CCType visibility, OwnerNode<Owner> owner, StringNode key) : this(visibility, owner, key, IntNode.ZERO)
    {

    }


    // cache the {key}_{int}.
    private sealed record CachedKey(string Key, int Index, string Name);
    private CachedKey? _cache;

    private string LocationName(GameContext context)
    {
        string key = _key.GetString(context);
        int index = _index.GetInt(context);

        var cache = _cache;
        if (cache is not null && cache.Index == index && _key is StringLiteralNode)
        {
            return cache.Name;
        }

        string name = key + CardStorage.delimiter + index;
        _cache = new CachedKey(key, index, name);
        
        return name;
    }

    public CardLocReference CardLoc(GameContext context)
    {
        string name = LocationName(context);
        Owner owner = _owner.GetWho(context);

        var fancy = new BaseCardLocReference()
        {
            cardList = owner.cardBins[_visibility, name],
            locIdentifier = CardLocTypes.TOP,
#if DEBUGGING
            name = owner.name + " " + _visibility + " " + name
#endif
        };

        return fancy;
    }
}