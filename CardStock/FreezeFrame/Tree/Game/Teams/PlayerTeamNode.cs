using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Game.Players;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class PlayerTeamNode(PlayerNode node) : TeamNode
{
    private readonly PlayerNode _node = node;


    public Team GetWho(GameContext context)
    {
        return _node.GetWho(context).team;
    }
}