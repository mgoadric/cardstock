namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntMultiplyNode(IntNode[] nodes) : IntNode
{
    private readonly IntNode[] _nodes = nodes;

    public int GetInt(GameContext context)
    {
        int value = _nodes[0].GetInt(context);

        for (int i = 1; i < _nodes.Length; i++)
        {
            value *= _nodes[i].GetInt(context);
        }

        return value;
    }
}