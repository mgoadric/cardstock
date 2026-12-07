using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Aggregation;

namespace CardStock.FreezeFrame.Tree.Choice;

public enum LetBody 
{ 
    Multiaction,
    Action,
    Condact 
}

public class LetChoiceNode(ObjectProviderNode<object> value, string variable, ChoiceNode body, LetBody kind) : ChoiceNode
{
    private readonly ObjectProviderNode<object> _value = value;
    private readonly string _variable = variable;
    private readonly ChoiceNode _body = body;
    private readonly LetBody _kind = kind;

    public void Expand(GameContext context, ChoiceState state)
    {
        var item = _value.Process(context);

        context.PutVariable(_variable, item);
        state.Current.Push(_body);
        state.Current.Level++;
        state.Actions.Push(new LoopAction(_variable, item, state.Current.Level));
    }

    public List<GameActionCollection> RunMultiaction(GameContext context)
    {
        var ret = new List<GameActionCollection>();
        context.PutVariable(_variable, _value.Process(context));

        switch (_kind)
        {
            case LetBody.Multiaction:
                ret.AddRange(_body.RunMultiaction(context));
                break;
            case LetBody.Action:
                ret.Add(((ActionChoiceNode) _body).GetActions(context));
                break;
            case LetBody.Condact:
                _body.RunCondact(context);
                break;
        }

        context.RemoveVariable(_variable);
        
        return ret;
    }
}
