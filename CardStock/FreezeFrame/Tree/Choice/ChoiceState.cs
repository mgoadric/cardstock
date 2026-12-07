using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Choice;

// working state for recursedo distribution
public sealed class ChoiceState
{
    public ChoiceStack Current { get; set; }

    public Stack<ChoiceStack> Pending { get; } = new(100);

    public Stack<GameAction> Actions { get; } = new(100);

    public Stack<Dictionary<string, object>> Data { get; } = new(100);

    public ChoiceState(ChoiceNode root)
    {
        Current = new ChoiceStack();
        Current.Push(root);
        Pending.Push(Current);
    }
}
