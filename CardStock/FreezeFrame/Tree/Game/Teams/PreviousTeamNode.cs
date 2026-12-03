using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class PreviousTeamNode : TeamNode
{
    public Team GetWho(GameContext context)
    {
        return context.Game().CurrentTeam().PeekPrevious();
    }
}