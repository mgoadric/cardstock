using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntRangeNode(IntNode left, IntNode right) : CollectionNode
{
    private readonly IntNode _left = left;
    private readonly IntNode _right = right;
    public IEnumerable<object> GetCollection(GameContext context)
    {
        int start = _left.GetInt(context);
        int end = _right.GetInt(context);

        List<object> lst = new(end - start);

        for (int i = start; i <= end; i++)
        {
            lst.Add(i);
        }

        return lst;
    }
}