using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game;

public interface OwnerNode<out T> : IGameNode where T : Owner
{
    T GetWho(GameContext context);
}