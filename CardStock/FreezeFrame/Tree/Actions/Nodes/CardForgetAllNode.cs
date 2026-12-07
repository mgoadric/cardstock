using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CardForgetAllNode(CardLocNode node, CardForgetNode action) : MultiGameActionNode
{
    private readonly CardLocNode _node = node;
    private readonly CardForgetNode _action = action;

    public GameActionCollection GetActions(GameContext context)
    {
        GameActionCollection collection = new();

        var loc = _node.CardLoc(context);
        int idx = loc.cardList.Count;

        for (int i = 0; i < idx; i++)
        {
            collection.Add(_action.GetAction(context));
        }

        return collection;
    }
}