namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardLocsJoinerNode(CardLocNode[] nodes) : CardLocsNode
{
    private readonly CardLocNode[] _nodes = nodes;

    public CardLocReference[] GetCardLocs(GameContext context)
    {
        CardLocReference[] references = new CardLocReference[_nodes.Length];

        for (int i = 0; i < _nodes.Length; i++)
        {
            references[i] = _nodes[i].CardLoc(context);
        }

        return references;
    }
}