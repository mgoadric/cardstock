using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageIndexedNode(OwnerNode<Owner> owner, StringNode name, CCType visibility) : CardLocsNode
{
    private readonly OwnerNode<Owner> _owner = owner;
    private readonly StringNode _name = name;
    private readonly CCType _visibility = visibility;

    public CardLocReference[] GetCardLocs(GameContext context)
    {
        Owner player = _owner.GetWho(context);
        string name = _name.GetString(context);

        var bins = player.cardBins.Indexed(_visibility, name + CardStorage.delimiter);
        CardLocReference[] ret = new CardLocReference[bins.Count];
        int i = 0;

        foreach (CardCollection cc in bins)
        {
            ret[i] = new BaseCardLocReference()
            {
                cardList = cc,
#if DEBUGGING
                name = cc.name,
#endif
            };
            i++;
        }

        return ret;
    }
}