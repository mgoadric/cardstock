using System.Diagnostics;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CopyActionNode(CardLocNode origin, CardLocNode other) : ActionSupplierNode
{
    private readonly CardLocNode _origin = origin;
    private readonly CardLocNode _other = other;

    public GameAction GetAction(GameContext context)
    {
        var cardOne = _origin.CardLoc(context);

        if (cardOne.Count() == 0)
        {
            Debug.WriteLine("Copying from empty");
            throw new InvalidOperationException();
        }
        var cardTwo = _other.CardLoc(context);
        return new CardRememberAction(cardOne, cardTwo, context.Script());
    }
}