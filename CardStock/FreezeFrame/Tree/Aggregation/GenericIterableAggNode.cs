using System.Diagnostics;
using CardStock.FreezeFrame.Tree.Actions;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Aggregation;

public class GenericIterableAggNode<T>(CollectionNode collection, string key, ObjectProviderNode<T> tree) : IterableAggNode<T>
{
    private readonly CollectionNode _collectionNode = collection;
    private readonly string _key = key;
    private readonly ObjectProviderNode<T> _tree = tree;

    public List<T> Collect(GameContext context)
    {
        var stor = _collectionNode.GetCollection(context);
        var ret = new List<T>(20);

        foreach (var t in stor)
        {
            Debug.WriteLine("Iterating over aggregation of: " + t.GetType());
            context.PutVariable(_key, t);

            var post = _tree.Process(context);

            if (post is not null)
            {
                ret.Add(post);
            }

            context.RemoveVariable(_key);
        }

        return ret;
    }
}