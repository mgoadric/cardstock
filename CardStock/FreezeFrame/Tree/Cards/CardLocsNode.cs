namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardLocsNode : IGameNode
{
    CardLocReference[] GetCardLocs(GameContext context);
}