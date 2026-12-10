using CardStock.CardEngine;
using CardStock.FreezeFrame.Reference;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageSubsetNode(CardLocNode location) : CardLocsNode
{
    private readonly CardLocNode _location = location;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var loc = _location.CardLoc(context);

        // uids for indexing
        int[] uids = loc.AllCards().IdsToArray();
        CardSource source = context.Game().cardSource;

        int cardCount = uids.Length;
        uint subsetCount = (uint)(1 << cardCount) - 1;
        var returnList = new SubsetCardLocReference[subsetCount];

        for (uint i = 1; i <= subsetCount; i++)
        {
            returnList[i - 1] = new SubsetCardLocReference(source, uids, i)
            {
#if DEBUGGING
                name = "{subset " + i + " from " + loc.name + "}"
#endif
            };
        }

        return returnList;
    }
}