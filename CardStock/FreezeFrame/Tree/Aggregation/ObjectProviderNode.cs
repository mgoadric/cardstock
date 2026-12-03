namespace CardStock.FreezeFrame.Tree.Aggregation;

public interface ObjectProviderNode<out T> : IGameNode
{
    T Process(GameContext context);
}