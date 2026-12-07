using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CreateCardsActionNode(CardLocNode location, CardTreeNode node, StringNode name) : ActionSupplierNode
{
    private readonly CardLocNode _location = location;
    private readonly CardTreeNode _node = node;
    private readonly StringNode _name = name;

    public GameAction GetAction(GameContext context)
    {
        return new CreateCardsAction(
            _location.CardLoc(context).cardList,
            _node.GetCardTree(context),
            _name.GetString(context),
            context.Game(),
            context.Script()
        );
    }
}