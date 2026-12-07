using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class DirectAttributeNode(string key, string value, CardAttributeNode node) : SingleCardAttributeNode
{
    private readonly string _key = key;
    private readonly string _value = value;
    private readonly CardAttributeNode _node = node;

    public AttributeNode Attribute(GameContext context)
    {
        return new AttributeNode()
        {
            Key = _key,
            Value = _value,
            children = _node.GetAttributes(context),
        };
    }
}