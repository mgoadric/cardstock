using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Cards.Filters;

public class BooleanFilterNode(BooleanNode boolean, string key) : CardFilterNode
{
    private readonly BooleanNode _boolean = boolean;
    private readonly string _key = key;
    public List<Card> Filter(GameContext context, List<Card> cards)
    {
        return [.. cards.Where((card) =>
        {
            context.PutVariable(_key, card);
            bool result = _boolean.GetBoolean(context);
            context.RemoveVariable(_key);

            return result;
        })];
    }
}