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


    public CardLocReference CardLoc(GameContext context)
    {
        string name = _key.GetString(context) + CardStorage.delimiter + _index.GetInt(context);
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