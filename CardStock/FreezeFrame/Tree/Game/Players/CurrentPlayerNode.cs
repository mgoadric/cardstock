using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class CurrentPlayerNode : PlayerNode
{
    public Player GetWho(GameContext context)
    {
        return context.Game().CurrentPlayer().Current();
    }
}