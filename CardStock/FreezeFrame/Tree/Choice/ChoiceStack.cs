namespace CardStock.FreezeFrame.Tree.Choice;

public sealed class ChoiceFrame
{
    public readonly ChoiceNode? Node;
    public readonly string? Variable;
    public readonly object? Item;

    public ChoiceFrame(ChoiceNode node) { Node = node; }
    public ChoiceFrame(string variable, object? item) { Variable = variable; Item = item; }
}

public sealed class ChoiceStack
{
    private Stack<ChoiceFrame> _frames = new(100);
    public int Level { get; set; }

    public int Count => _frames.Count;

    public void Push(ChoiceNode node) => _frames.Push(new ChoiceFrame(node));
    public void PushRemove(string variable) => _frames.Push(new ChoiceFrame(variable, null));
    public void PushBind(string variable, object item) => _frames.Push(new ChoiceFrame(variable, item));
    public ChoiceFrame Pop() => _frames.Pop();

    public ChoiceStack Copy()
    {
        return new ChoiceStack
        {
            _frames = new Stack<ChoiceFrame>(_frames),
            Level = Level + 1,
        };
    }
}
