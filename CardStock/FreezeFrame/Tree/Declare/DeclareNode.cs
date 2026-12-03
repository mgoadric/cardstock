namespace CardStock.FreezeFrame.Tree.Declare;

public interface DeclareNode : IGameNode
{
    void Declare(GameContext context);
}