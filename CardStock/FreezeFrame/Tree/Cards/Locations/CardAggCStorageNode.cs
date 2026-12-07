using System.Diagnostics;
using CardStock.FreezeFrame.Tree.Aggregation;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardAggCStorageNode(GenericIterableAggNode<CardLocReference> iterableAgg) : CardLocsNode
{
    private readonly GenericIterableAggNode<CardLocReference> _iterableAgg = iterableAgg;

    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var ret = _iterableAgg.Collect(context);

        Debug.WriteLine(ret.Count);

        return ret.ToArray();
    }
}