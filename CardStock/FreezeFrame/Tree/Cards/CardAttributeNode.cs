using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardAttributeNode : IGameNode
{
    List<AttributeNode> GetAttributes(GameContext context);
}