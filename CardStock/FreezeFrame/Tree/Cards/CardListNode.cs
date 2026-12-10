using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardListNode : IGameNode
{
    // view of cards without a copy
    CardView GetCards(GameContext context);
}