namespace CardStock.FreezeFrame.Tree.Stage;

public interface StageNode
{
    string GetName(GameContext context);
    void ProcessStage(GameContext context);
}