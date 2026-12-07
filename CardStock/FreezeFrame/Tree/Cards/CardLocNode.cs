using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Cards;

public interface CardLocNode : IGameNode, CollectionNode
{
    CardLocReference CardLoc(GameContext context);

    IEnumerable<object> CollectionNode.GetCollection(GameContext context)
    {
        return CardLoc(context).cardList.AllCards();
    }
}