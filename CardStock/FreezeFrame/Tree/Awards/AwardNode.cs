using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Awards;

public class AwardNode(IntNode node, SubAwardNode[] subs) : IGameNode
{
    private readonly IntNode _node = node;
    private readonly SubAwardNode[] _subs = subs;

    public int GetReward(GameContext context)
    {
        return _node.GetInt(context);
    }

    public SubAwardNode[] GetSubAwards()
    {
        return _subs;
    }
}