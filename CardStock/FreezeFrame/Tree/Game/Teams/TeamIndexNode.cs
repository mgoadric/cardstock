using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class TeamIndexNode(IntNode node) : TeamNode
{
    private readonly IntNode _node = node;

    public Team GetWho(GameContext context)
    {
        return context.Game().teams[_node.GetInt(context) - 1];
    }
}