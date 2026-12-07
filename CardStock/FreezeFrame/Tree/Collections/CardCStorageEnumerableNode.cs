using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Collections;

public class CardCStorageEnumerableNode(CardLocNode node) : CollectionNode
{
    private readonly CardLocNode _node = node;

    public IEnumerable<object> GetCollection(GameContext context)
    {
        return _node.CardLoc(context).cardList.AllCards();
    }
}