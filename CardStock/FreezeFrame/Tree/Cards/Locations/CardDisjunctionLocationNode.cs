using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardDisjunctionLocationNode(CardLocsNode locations) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference CardLoc(GameContext context)
    {
#if DEBUGGING
        string name = "";
#endif

        var allLocs = _locations.GetCardLocs(context);

        Dictionary<int, int> cardCount = [];
        foreach (var locs in allLocs)
        {
#if DEBUGGING
            name += locs.name + " ";
#endif
            foreach (int uid in locs.AllCards().Ids())
            {
                cardCount[uid] = cardCount.GetValueOrDefault(uid) + 1;
            }
        }

        List<int> ids = [];
        foreach (KeyValuePair<int, int> kvp in cardCount)
        {
            if (kvp.Value == 1)
            {
                ids.Add(kvp.Key);
            }
        }
#if DEBUGGING
        name = name[..^1];
#endif

        var fancy = new VirtualCardLocReference(context.Game().cardSource, ids)
        {
#if DEBUGGING
            name = name + "{DISJUNCTION}"
#endif
        };

        return fancy;
    }
}