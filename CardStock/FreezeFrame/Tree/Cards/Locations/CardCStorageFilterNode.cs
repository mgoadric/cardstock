using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Cards.Filters;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardCStorageFilterNode(CardListNode list, CardFilterNode filter) : CardLocNode
{
    private readonly CardListNode _list = list;
    private readonly CardFilterNode _filter = filter;

    public CardLocReference CardLoc(GameContext context)
    {
        List<Card> cards = _list.GetCards(context);
        CardCollection collection = new(CCType.VIRTUAL, _filter.Filter(context, cards));

        return new CardLocReference()
        {
            cardList = collection,
            name = "{filter}"
        };
    }
}