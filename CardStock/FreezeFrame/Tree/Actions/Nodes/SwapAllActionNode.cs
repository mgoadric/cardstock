using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards.Locations;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class SwapAllActionNode(CardSubLocationNode origin, CardSubLocationNode other) : ActionSupplierNode
{
    private readonly CardSubLocationNode _origin = origin;
    private readonly CardSubLocationNode _other = other;

    public GameAction GetAction(GameContext context)
    {
        CardLocReference first = _origin.CardLoc(context);
        if (first.Count() == 0)
        {
            Console.WriteLine("Swapping all from empty, " + first);
            throw new InvalidOperationException();
        }

        CardLocReference second = _other.CardLoc(context);
        if (second.Count() == 0)
        {
            Console.WriteLine("Swapping all from empty," + second);
            throw new InvalidOperationException();
        }

        return new CardSwapAllAction(first, second, context.Script());
    }
}