using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class MoveAllActionNode(CardLocNode node, CardMoveNode action) : MultiGameActionNode
{
    private readonly CardLocNode _node = node;
    private readonly CardMoveNode _move = action;

    public GameActionCollection GetActions(GameContext context)
    {
        var ret = new GameActionCollection();
        var loc = _node.CardLoc(context);

        int idx = loc.cardList.Count;
        for (int i = 0; i < idx; i++)
        {
            ret.Add(_move.GetAction(context));
        }

        return ret;
    }
}