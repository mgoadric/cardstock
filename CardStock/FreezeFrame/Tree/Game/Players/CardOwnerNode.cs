using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class CardOwnerNode(CardLocNode location) : PlayerNode
{
    private readonly CardLocNode _location = location;

    public Player GetWho(GameContext context)
    {
        var loc = _location.CardLoc(context);

        return (Player)loc.source.LocationOf(loc.Get()).owner.owner;
    }
}