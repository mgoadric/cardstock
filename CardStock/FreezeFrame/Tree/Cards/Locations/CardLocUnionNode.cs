using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardLocUnionNode(CardLocsNode locations) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference CardLoc(GameContext context)
    {
#if DEBUGGING
        string name = "";
#endif

        var allLocs = _locations.GetCardLocs(context);

        List<int> ids = [];
        foreach (var locs in allLocs)
        {
#if DEBUGGING
            name += locs.name + " ";
#endif

            locs.AllCards().AddIdsTo(ids);  // duplicates should be gone?
        }

#if DEBUGGING
        name = name[..^1];
#endif

        var fancy = new VirtualCardLocReference(context.Game().cardSource, ids)
        {
#if DEBUGGING
            name = name + "{UNION}"
#endif
        };

        return fancy;
    }
}