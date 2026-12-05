using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Choice;

public class AnyChoiceNode(CollectionNode collection, string variable, ChoiceNode body) : ChoiceNode
{
    private readonly CollectionNode _collection = collection;
    private readonly string _variable = variable;
    private readonly ChoiceNode _body = body;

    public void Expand(GameContext context, ChoiceState state)
    {
        var items = _collection.GetCollection(context).ToList();
        if (items.Count == 0)
        {
            return;
        }

        state.Current.Push(_body);

        for (int i = 1; i < items.Count; i++)
        {
            var copy = state.Current.Copy();
            state.Pending.Push(copy);
            state.Actions.Push(new LoopAction(_variable, items[i], copy.Level));
        }

        context.PutVariable(_variable, items[0]);
        state.Current.Level++;
        state.Actions.Push(new LoopAction(_variable, items[0], state.Current.Level));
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
