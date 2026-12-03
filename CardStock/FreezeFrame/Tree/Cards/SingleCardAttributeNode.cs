using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface SingleCardAttributeNode : IGameNode
{
    AttributeNode Attribute(GameContext context);
}