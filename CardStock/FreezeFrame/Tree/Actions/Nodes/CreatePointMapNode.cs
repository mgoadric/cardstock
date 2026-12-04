using System.Text;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Awards;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CreatePointMapNode(PointStorageNode points, AwardNode[] awards) : ActionSupplierNode
{
    private readonly PointStorageNode _points = points;
    private readonly AwardNode[] _awards = awards;

    public GameAction GetAction(GameContext context)
    {
        var bin = _points.GetStorage(context);

        List<ValueTuple<string, string, int>> temp = [];

        foreach (var award in _awards)
        {
            StringBuilder key = new();
            StringBuilder value = new();
            int reward = award.GetReward(context);

            foreach (var subAward in award.GetSubAwards())
            {
                key.Append(subAward.GetKey(context)).Append(',');
                value.Append(subAward.GetValue(context)).Append(',');
            }

            --key.Length;
            --value.Length;
            string k = key.ToString();
            string v = value.ToString();
            temp.Add(new ValueTuple<string, string, int>(k, v, reward));
        }

        var map = new PointMap(temp, context.Game());
        return new SetAction<PointTable>(bin.Storage, bin.Key, map, context.Script());
    }
}