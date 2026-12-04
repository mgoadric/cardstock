using System.Collections;
using System.Numerics;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Reference;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageSubsetNode(CardLocNode location) : CardLocsNode
{
    private readonly CardLocNode _location = location;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var loc = _location.CardLoc(context);
        var cards = loc.AllCards() as IList<Card> ?? [.. loc.AllCards()];

        int cardCount = cards.Count;

        uint subsetCount = (uint)(1 << cardCount) - 1;

        var returnList = new CardLocReference[subsetCount];

        for (uint i = 1; i <= subsetCount; i++)
        {
            int count = BitOperations.PopCount(i);
            var subset = new List<Card>(count);

            for (int j = 0; j < cardCount; j++)
            {
                if ((i & (1u << j)) != 0)
                {
                    subset.Add(cards[j]);
                }
            }

            returnList[i - 1] = new VirtualCardLocReference(subset)
            {
#if DEBUGGING
                name = "{subset " + i + " from " + loc.name + "}"
#endif
            };
        }

        return returnList;
    }
}