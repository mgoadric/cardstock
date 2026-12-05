using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Declare.Types;

public class DeclareIntNode(string key, IntNode node) : DeclareNode
{
    private readonly string _key = key;
    private readonly IntNode _node = node;

    public void Declare(GameContext context)
    {
        context.PutVariable(_key, _node.GetInt(context));
    }
}