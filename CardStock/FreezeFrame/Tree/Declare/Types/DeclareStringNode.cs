using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Declare.Types;

public class DeclareStringNode(string key, StringNode node) : DeclareNode
{
    private readonly string _key = key;
    private readonly StringNode _node = node;

    public void Declare(GameContext context)
    {
        context.PutVariable(_key, _node.GetString(context));
    }
}