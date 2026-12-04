using CardStock.FreezeFrame.Tree.Aggregation;
using CardStock.FreezeFrame.Tree.Booleans;
using CardStock.FreezeFrame.Tree.Collections;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Choice;

public class IntValueNode(IntNode node) : ObjectProviderNode<object>
{
    public object Process(GameContext context) => node.GetInt(context);
}

public class BoolValueNode(BooleanNode node) : ObjectProviderNode<object>
{
    public object Process(GameContext context) => node.GetBoolean(context);
}

public class StringValueNode(StringNode node) : ObjectProviderNode<object>
{
    public object Process(GameContext context) => node.GetString(context);
}

public class CollectionValueNode(CollectionNode node) : ObjectProviderNode<object>
{
    public object Process(GameContext context) => node.GetCollection(context);
}
