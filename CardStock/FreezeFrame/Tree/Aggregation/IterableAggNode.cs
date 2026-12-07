namespace CardStock.FreezeFrame.Tree.Aggregation;

public interface IterableAggNode<T> : IGameNode
{
    List<T> Collect(GameContext context);
}