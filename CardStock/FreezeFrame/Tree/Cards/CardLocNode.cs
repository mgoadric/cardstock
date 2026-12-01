namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardLocNode : IGameNode
{
    CardLocReference CardLoc(GameContext context);
}