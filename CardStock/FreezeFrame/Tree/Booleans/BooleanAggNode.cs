using CardStock.FreezeFrame.Tree.Aggregation;

namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanAggNode(GenericIterableAggNode<bool> iterable, string mode) : BooleanNode
{
    private readonly GenericIterableAggNode<bool> _iterable = iterable;
    private readonly string _mode = mode;

    public bool GetBoolean(GameContext context)
    {
        var ret = iterable.Collect(context);

        if (_mode == "all")
        {
            var all = true;
            foreach (bool value in ret)
            {
                all &= value;
            }

            return all;
        }
        else
        {
            foreach (bool value in ret)
            {
                if (value) return false;
            }

            return false;
        }
    }
}