using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Attributes;

public class TopLevelAttributeNode(SingleCardAttributeNode[] nodes) : CardAttributeNode
{
    private readonly SingleCardAttributeNode[] _nodes = nodes;

    public List<AttributeNode> GetAttributes(GameContext context)
    {
        var ret = new List<AttributeNode>();

        foreach (var node in _nodes)
        {
            ret.Add(node.Attribute(context));
        }

        return ret;
    }
}