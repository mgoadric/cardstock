using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Game;

public interface OwnerListNode<out T> : IGameNode, CollectionNode where T : Owner
{
    IEnumerable<T> GetOwners(GameContext context);

    IEnumerable<object> CollectionNode.GetCollection(GameContext context)
    {
        return GetOwners(context);
    }
}