using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions;

public class GameCollectionActionNode(GameActionCollection collection) : MultiGameActionNode
{
    public GameActionCollection GetActions(GameContext context)
    {
        return collection;
    }
}