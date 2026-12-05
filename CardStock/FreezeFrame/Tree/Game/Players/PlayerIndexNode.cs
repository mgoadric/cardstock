using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class PlayerIndexNode(IntNode node) : PlayerNode
{
    private readonly IntNode _node = node;

    public Player GetWho(GameContext context)
    {
        return context.Game().players[_node.GetInt(context) - 1];
    }
}