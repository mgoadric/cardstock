using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class NextTeamNode : TeamNode
{
    public Team GetWho(GameContext context)
    {
        return context.Game().CurrentTeam().PeekNext();
    }
}