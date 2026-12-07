using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Aggregation.Aggregates;

public class IntStorageProviderNode(IntStorageNode node) : ObjectProviderNode<StorageReference<int>>
{
    private readonly IntStorageNode _node = node;
    public StorageReference<int> Process(GameContext context)
    {
        return _node.GetStorage(context);
    }
}