using CardStock.FreezeFrame.Tree.Booleans;
using CardStock.FreezeFrame.Tree.Choice;

namespace CardStock.FreezeFrame.Tree.Stage;

public interface FlowNode : IGameNode { }

public enum FlowKind
{
    Player,
    Team
}

public sealed class StageFlowNode(FlowKind kind, BooleanNode? end, IReadOnlyList<FlowNode> children) : FlowNode
{
    public FlowKind Kind { get; } = kind;

    public BooleanNode? End { get; } = end;

    public IReadOnlyList<FlowNode> Children { get; } = children;
}

public sealed class ChoiceFlowNode(ChoiceBlockNode block) : FlowNode
{
    public readonly ChoiceBlockNode Block = block;
}

public sealed class MultiactionFlowNode(ChoiceNode node) : FlowNode
{
    public readonly ChoiceNode Node = node;
}

public sealed class SkipFlowNode : FlowNode
{
    public static readonly SkipFlowNode Instance = new();
    private SkipFlowNode() { }
}

public sealed class UnsupportedFlowNode(string message) : FlowNode
{
    public readonly string Message = message;
}
