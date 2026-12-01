using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class ProcessMoveNode : ActionSupplierNode
{
    private readonly CardLocNode _from;
    private readonly CardLocNode _to;

    public ProcessMoveNode(CardLocNode card, CardLocNode to)
    {
        this._from = card;
        this._to = to;
    }

    public GameAction GetAction(GameContext context)
    {
        var c = _from.CardLoc(context);

        if (c.Count() == 0)
        {
            throw new InvalidOperationException("Moving from empty!");
        }

        var loc = _to.CardLoc(context);

        return new CardMoveAction(c, loc, context.Script());
    }
}