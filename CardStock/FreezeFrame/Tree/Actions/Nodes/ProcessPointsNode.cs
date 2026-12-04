using System.Text;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Awards;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class ProcessPointsNode : ActionSupplierNode
{
    private readonly PointStorageNode _pointStorage;
    private readonly AwardNode[] _awardNodes;

    public ProcessPointsNode(PointStorageNode point, AwardNode[] awardNodes)
    {
        _pointStorage = point;
        _awardNodes = awardNodes;
    }

    public GameAction GetAction(GameContext context)
    {
        return null!;
    }

    private SetAction<PointTable> _ProcessPoints(GameContext context)
    {
        List<ValueTuple<string, string, int>> temp = [];
        var bin = _pointStorage.GetStorage(context);

        foreach (AwardNode node in _awardNodes)
        {
            int reward = node.GetReward(context);

            StringBuilder key = new();
            StringBuilder value = new();

            foreach (SubAwardNode subAward in node.GetSubAwards())
            {
                key.Append(subAward.GetKey(context)).Append(", ");
                value.Append(subAward.GetValue(context)).Append(", ");
            }

            --key.Length;
            --value.Length;
            string k = key.ToString();
            string v = value.ToString();

            temp.Add(new ValueTuple<string, string, int>(k, v, reward));
        }

        PointTable setValue = new PointMap(temp, context.Game());

        return new SetAction<PointTable>(
            bin.Storage,
            bin.Key,
            setValue,
            context.Script()
        );
    }
}