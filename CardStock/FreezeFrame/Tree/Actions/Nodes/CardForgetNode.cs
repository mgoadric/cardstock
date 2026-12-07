using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CardForgetNode(CardLocNode node) : ActionSupplierNode
{
    private readonly CardLocNode _node = node;

    public GameAction GetAction(GameContext context)
    {
        return new CardForgetAction(
            _node.CardLoc(context), context.Script()
        );
    }
}