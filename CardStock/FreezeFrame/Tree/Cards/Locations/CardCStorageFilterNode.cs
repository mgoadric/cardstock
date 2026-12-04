using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardCStorageFilterNode(CardListNode cards, BooleanNode conditional, string key) : CardLocNode
{
    private readonly CardListNode _cards = cards;
    private readonly string _key = key;
    private readonly BooleanNode _conditional = conditional;

    public CardLocReference CardLoc(GameContext context)
    {
        var cList = new CardCollection(CCType.VIRTUAL);

        var loc = _cards.GetCards(context);

        foreach (var card in loc)
        {
            context.PutVariable(_key, card);

            if (_conditional.GetBoolean(context))
            {
                cList.Add(card);
            }

            context.RemoveVariable(_key);
        }

        var fancy = new BaseCardLocReference()
        {
            cardList = cList,
#if DEBUGGING
            name = "{filter}"
#endif
        };

        return fancy;
    }
}