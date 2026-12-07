using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions;

public interface MultiGameActionNode : IGameNode
{
    GameActionCollection GetActions(GameContext context);
}