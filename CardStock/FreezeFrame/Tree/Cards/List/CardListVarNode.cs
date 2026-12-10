using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.List;

public class CardListVarNode(string key) : CardListNode
{
    private readonly string _key = key;
    public CardView GetCards(GameContext context)
    {
        var stor = context.GetVariable(_key);

        return stor switch
        {
            CardLocReference reference => reference.AllCards(),
            CardView view => view,
            List<Card> cards => new CardView(context.Game().cardSource, cards.ConvertAll(c => c.uid)),
            _ => throw new InvalidOperationException(_key + " not of type card loc or list!")
        };
    }
}