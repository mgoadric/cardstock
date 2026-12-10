using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.List;

public class CardLocListNode(CardLocNode location) : CardListNode
{
    private readonly CardLocNode _location = location;

    public CardView GetCards(GameContext context)
    {
        return _location.CardLoc(context).AllCards();
    }
}