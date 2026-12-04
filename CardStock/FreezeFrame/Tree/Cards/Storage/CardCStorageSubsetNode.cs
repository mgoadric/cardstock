using CardStock.CardEngine;
using CardStock.FreezeFrame.Reference;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageSubsetNode(CardLocNode location) : CardLocsNode
{
    private readonly CardLocNode _location = location;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var loc = _location.CardLoc(context);

        // array for indexing
        Card[] cards = loc.AllCards().ToArray();

        int cardCount = cards.Length;
        uint subsetCount = (uint)(1 << cardCount) - 1;
        var returnList = new SubsetCardLocReference[subsetCount];

        for (uint i = 1; i <= subsetCount; i++)
        {
            returnList[i - 1] = new SubsetCardLocReference(cards, i)
            {
#if DEBUGGING
                name = "{subset " + i + " from " + loc.name + "}"
#endif
            };
        }

        return returnList;
    }
}