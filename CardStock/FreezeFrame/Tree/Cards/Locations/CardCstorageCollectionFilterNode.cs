using CardStock.FreezeFrame.Tree.Booleans;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardCstorageCollectionFilterNode(CardLocsNode locations, BooleanNode conditional, string key) : CardLocsNode
{
    private readonly CardLocsNode _locations = locations;
    private readonly BooleanNode _conditional = conditional;
    private readonly string _key = key;

    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var locs = _locations.GetCardLocs(context);
        var ret = new List<CardLocReference>(locs.Length);

        for (int i = 0; i < locs.Length; i++)
        {
            var loc = locs[i];

            context.PutVariable(_key, loc);

            if (loc.Count() > 0 && _conditional.GetBoolean(context))
            {
                ret.Add(loc);
            }

            context.RemoveVariable(_key);
        }

        return [.. ret];
    }
}