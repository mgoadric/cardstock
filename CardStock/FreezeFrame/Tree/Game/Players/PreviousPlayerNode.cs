using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class PreviousPlayerNode : PlayerNode
{
    public Player GetWho(GameContext context)
    {
        return context.Game().CurrentPlayer().PeekPrevious();
    }
}