using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Aggregation.Aggregates;

public class LocationProviderNode(CardLocNode location) : ObjectProviderNode<CardLocReference>
{
    private readonly CardLocNode _location = location;

    public CardLocReference Process(GameContext context)
    {
        return _location.CardLoc(context);
    }
}