using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Cards;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Numbers.Operands;

public class IntCardScoreNode : IntNode
{
    private readonly CardLocNode _cardNode;
    private readonly PointStorageNode _scoring;

    public IntCardScoreNode(CardLocNode cardNode, PointStorageNode scoring)
    {
        _cardNode = cardNode;
        _scoring = scoring;
    }

    public int GetInt(GameContext context)
    {
        if (_cardNode is Cards.Locations.VarCardNode v && v.TryGetCard(context, out var direct))
        {
            return _scoring.GetStorage(context).Get().GetScore(direct);
        }

        return _scoring.GetStorage(context).Get().GetScore(_cardNode.CardLoc(context).Get());
    }
}
