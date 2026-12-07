using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.List;

public class CardListVarNode(string key) : CardListNode
{
    private readonly string _key = key;
    public List<Card> GetCards(GameContext context)
    {
        var stor = context.GetVariable(_key);

        return stor switch
        {
            CardLocReference reference => reference.cardList.AllCardsList(),
            List<Card> cards => cards,
            _ => throw new InvalidOperationException(_key + " not of type card loc or list!")
        };
    }
}