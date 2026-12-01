namespace CardStock.FreezeFrame.Tree.Aggregation;

public interface ObjectProviderNode<T> : IGameNode
{
    T Process(GameContext context);
}