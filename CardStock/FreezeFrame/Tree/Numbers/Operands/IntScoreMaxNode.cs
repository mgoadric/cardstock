using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Cards;
using CardStock.FreezeFrame.Tree.Collections;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntScoreMaxNode : IntNode
{
    private readonly CardLocNode _location;
    private readonly StorageNode<PointMap> _scoring;

    public IntScoreMaxNode(CardLocNode collection, StorageNode<PointMap> scoring)
    {
        _location = collection;
        _scoring = scoring;
    }

    public int GetInt(GameContext context)
    {
        var maximum = -1;
        var scoring = _scoring.GetStorage(context).Get();

        foreach (var item in _location.CardLoc(context).cardList.AllCards())
        {
            maximum = Math.Max(maximum, scoring.GetScore(item));
        }

        return maximum;
    }
}
