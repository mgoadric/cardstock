using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class WrappedAttributeNode(CardAttributeNode[] nodes) : CardAttributeNode
{
    private readonly CardAttributeNode[] _nodes = nodes;
    public List<AttributeNode> GetAttributes(GameContext context)
    {
        List<AttributeNode> attrs = new();

        foreach (var b in _nodes)
        {
            attrs.AddRange(b.GetAttributes(context));
        }

        return attrs;
    }
}