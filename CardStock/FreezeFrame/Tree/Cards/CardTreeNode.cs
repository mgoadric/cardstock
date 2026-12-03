using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards;

public class CardTreeNode(SingleCardAttributeNode[] attributes) : IGameNode
{
    private readonly SingleCardAttributeNode[] _attributes = attributes;
    public CardTree GetCardTree(GameContext context)
    {
        List<AttributeNode> childs = [];

        for (int i = 0; i < _attributes.Length; ++i)
        {
            childs.Add(_attributes[i].Attribute(context));
        }

        return new CardTree
        {
            rootNode = new AttributeNode
            {
                Value = "Attrs",
                children = childs
            }
        };
    }
}