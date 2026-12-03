using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardLocsNode : CollectionNode
{
    CardLocReference[] GetCardLocs(GameContext context);

    IEnumerable<object> CollectionNode.GetCollection(GameContext context)
    {
        throw new NotImplementedException();
    }
}