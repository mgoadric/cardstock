using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CardShuffleActionNode(CardLocNode location) : ActionSupplierNode
{
    private readonly CardLocNode _location = location;

    public GameAction GetAction(GameContext context)
    {
        return new ShuffleAction(_location.CardLoc(context), context.Script(), context.GetRandom());
    }
}