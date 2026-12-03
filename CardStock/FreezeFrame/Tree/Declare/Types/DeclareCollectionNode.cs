using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Declare.Types;

public class DeclareCollectionNode(string key, CollectionNode node) : DeclareNode
{
    private readonly string _key = key;
    private readonly CollectionNode _node = node;

    public void Declare(GameContext context)
    {
        context.PutVariable(_key, _node.GetCollection(context));
    }
}