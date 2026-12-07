using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class BasicAttributeNode(string value, CardAttributeNode node) : SingleCardAttributeNode
{
    private readonly string _value = value;
    private readonly CardAttributeNode _node = node;

    public AttributeNode Attribute(GameContext context)
    {
        return new AttributeNode()
        {
            Value = _value,
            children = _node.GetAttributes(context)
        };
    }
}