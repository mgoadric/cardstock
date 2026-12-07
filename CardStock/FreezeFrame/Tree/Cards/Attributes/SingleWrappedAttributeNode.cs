using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class SingleWrappedAttributeNode(SingleCardAttributeNode[] nodes) : CardAttributeNode
{
    private readonly SingleCardAttributeNode[] _nodes = nodes;

    public List<AttributeNode> GetAttributes(GameContext context)
    {
        List<AttributeNode> attrs = new(_nodes.Length);

        foreach (var node in _nodes)
        {
            attrs.Add(node.Attribute(context));
        }

        return attrs;
    }
}