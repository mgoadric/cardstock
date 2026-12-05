using CardStock.FreezeFrame.Tree.Aggregation;
using CardStock.FreezeFrame.Tree.Collections;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntAggregateStorageNode(GenericIterableAggNode<StorageReference<int>> iterable) : IntNode
{
    private readonly GenericIterableAggNode<StorageReference<int>> _iterable = iterable;
    public int GetInt(GameContext context)
    {
        var lst = _iterable.Collect(context);
        int value = 0;

        foreach (var storage in lst)
        {
            value += storage.Get();
        }

        return value;
    }
}
