using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.List;

public class CardLocListNode(CardLocNode location) : CardListNode
{
    private readonly CardLocNode _location = location;

    public List<Card> GetCards(GameContext context)
    {
        return _location.CardLoc(context).cardList.AllCardsList();
    }
}