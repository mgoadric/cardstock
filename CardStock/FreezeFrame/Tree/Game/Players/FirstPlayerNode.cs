using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class FirstPlayerNode : OwnerNode<Owner>
{
    public static readonly FirstPlayerNode INSTANCE = new();

    public Owner GetWho(GameContext context)
    {
        return context.Game().table[0];
    }
}