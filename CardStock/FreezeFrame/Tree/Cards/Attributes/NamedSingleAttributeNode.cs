using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class NamedSingleAttributeNode(string key, string value) : SingleCardAttributeNode
{
    private readonly string _key = key;
    private readonly string _value = value;

    public AttributeNode Attribute(GameContext context)
    {
        return new AttributeNode()
        {
            Key = _key,
            Value = _value
        };
    }
}