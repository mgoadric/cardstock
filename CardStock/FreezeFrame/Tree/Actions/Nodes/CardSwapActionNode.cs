using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CardSwapActionNode(CardLocNode one, CardLocNode two) : ActionSupplierNode
{
    private readonly CardLocNode _one = one;
    private readonly CardLocNode _two = two;

    public GameAction GetAction(GameContext context)
    {
        var locOne = _one.CardLoc(context);
        if (locOne.Count() == 0)
        {
            Console.WriteLine("Swapping from empty, ");
            throw new InvalidOperationException();
        }
        var locTwo = _two.CardLoc(context);
        if (locTwo.Count() == 0)
        {
            Console.WriteLine("Swapping to empty,");
            throw new InvalidOperationException();
        }
        return new CardSwapAction(locOne, locTwo, context.Script());
    }
}