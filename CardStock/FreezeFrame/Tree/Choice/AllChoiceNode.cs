using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Choice;

public class AllChoiceNode(CollectionNode collection, string variable, ChoiceNode body) : ChoiceNode
{
    private readonly CollectionNode _collection = collection;
    private readonly string _variable = variable;
    private readonly ChoiceNode _body = body;

    public void Expand(GameContext context, ChoiceState state)
    {
        foreach (var item in _collection.GetCollection(context))
        {
            state.Current.PushRemove(_variable);
            state.Current.Push(_body);
            state.Current.PushBind(_variable, item);
        }
    }

    public List<GameActionCollection> RunMultiaction(GameContext context)
    {
        foreach (var item in _collection.GetCollection(context))
        {
            context.PutVariable(_variable, item);
            _body.RunCondact(context);
        }

        context.RemoveVariable(_variable);

        return [];
    }
}
