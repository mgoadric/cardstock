using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Choice;

public class SequenceChoiceNode(IReadOnlyList<ChoiceNode> children) : ChoiceNode
{
    private readonly IReadOnlyList<ChoiceNode> _children = children;

    public void Expand(GameContext context, ChoiceState state)
    {
        // stack ordering
        for (int i = _children.Count - 1; i >= 0; i--)
        {
            state.Current.Push(_children[i]);
        }
    }

    public List<GameActionCollection> RunMultiaction(GameContext context)
    {
        foreach (var child in _children)
        {
            child.RunCondact(context);
        }

        return [];
    }
}
