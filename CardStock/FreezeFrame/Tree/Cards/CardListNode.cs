using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardListNode : IGameNode
{
    List<Card> GetCards(GameContext context);
}