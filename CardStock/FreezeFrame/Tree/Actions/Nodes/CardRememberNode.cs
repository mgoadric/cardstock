using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CardRememberNode(CardLocNode one, CardLocNode two) : ActionSupplierNode
{
    private readonly CardLocNode _one = one;
    private readonly CardLocNode _two = two;

    public GameAction GetAction(GameContext context)
    {
        return new CardRememberAction(
            _one.CardLoc(context), _two.CardLoc(context), context.Script()
        );
    }
}