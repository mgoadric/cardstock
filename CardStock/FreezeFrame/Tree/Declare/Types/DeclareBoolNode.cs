using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Declare.Types;

public class DeclareBoolNode(string key, BooleanNode node) : DeclareNode
{
    private readonly string _key = key;
    private readonly BooleanNode _node = node;

    public void Declare(GameContext context)
    {
        context.PutVariable(_key, _node.GetBoolean(context));
    }
}