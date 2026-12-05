using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class CurrentTeamNode : TeamNode
{
    public Team GetWho(GameContext context)
    {
        return context.Game().CurrentTeam().Current();
    }
}