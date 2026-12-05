namespace CardStock.FreezeFrame.Tree.Collections;

public class StringCollectionNode(string[] collection) : CollectionNode
{
    private readonly string[] _collection = collection;

    public IEnumerable<object> GetCollection(GameContext context)
    {
        return _collection;
    }
}