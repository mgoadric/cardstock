using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Booleans;

namespace CardStock.FreezeFrame.Tree.Choice;

public class ConditionalChoiceNode(BooleanNode condition, ChoiceNode body) : ChoiceNode
{
    private readonly BooleanNode _condition = condition;
    private readonly ChoiceNode _body = body;

    public void Expand(GameContext context, ChoiceState state)
    {
        if (_condition.GetBoolean(context))
        {
            _body.Expand(context, state);
        }
    }

    public void RunCondact(GameContext context)
    {
        if (_condition.GetBoolean(context))
        {
            _body.RunCondact(context);
        }
    }

    public List<GameActionCollection> RunMultiaction(GameContext context)
    {
        throw new NotSupportedException("A conditional condact is not a multiaction.");
    }
}
