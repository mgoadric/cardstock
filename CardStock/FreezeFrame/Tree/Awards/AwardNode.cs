using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Awards;

public class AwardNode : IGameNode
{
    private readonly IntNode _intNode;
    private readonly SubAwardNode[] _subAwards;

    public int GetReward(GameContext context)
    {
        return _intNode.GetInt(context);
    }

    public SubAwardNode[] GetSubAwards()
    {
        return _subAwards;
    }
}