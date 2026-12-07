using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Collections;

public class CollectionFilterNode(CollectionNode collection, BooleanNode conditional, string key) : CollectionNode
{
    private readonly CollectionNode _collection = collection;
    private readonly BooleanNode _conditional = conditional;
    private readonly string _key = key;

    public IEnumerable<object> GetCollection(GameContext context)
    {
        var enumerable = _collection.GetCollection(context);
        var flist = new List<object>();

        foreach (var c in enumerable)
        {
            context.PutVariable(key, c);
            if (_conditional.GetBoolean(context))
            {
                flist.Add(c);
            }

            context.RemoveVariable(key);
        }

        return flist;
    }
}