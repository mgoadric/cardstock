using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Filters;

public interface FilterNode<T>
{
    List<T> Filter(GameContext context, List<T> values);
}