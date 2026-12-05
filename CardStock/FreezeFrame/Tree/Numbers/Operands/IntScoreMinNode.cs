using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Cards;
using CardStock.FreezeFrame.Tree.Collections;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntScoreMinNode : IntNode
{
    private readonly CardLocNode _location;
    private readonly StorageNode<PointMap> _scoring;


    public IntScoreMinNode(CardLocNode collection, StorageNode<PointMap> scoring)
    {
        _location = collection;
        _scoring = scoring;
    }

    public int GetInt(GameContext context)
    {
        var minimum = int.MaxValue;
        var scoring = _scoring.GetStorage(context).Get();

        foreach (var item in _location.CardLoc(context).cardList.AllCards())
        {
            if (item is not Card card)
            {
                throw new InvalidDataException("Score minimum requires cards.");
            }

            minimum = Math.Min(minimum, scoring.GetScore(card));
        }

        return minimum;
    }
}
