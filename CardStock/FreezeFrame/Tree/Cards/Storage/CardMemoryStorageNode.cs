using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardMemoryStorageNode(CardLocsNode locations, IntNode node, string identifier = "") : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    private readonly IntNode _node = node;
    private readonly string _identifier = identifier;

    public CardLocReference CardLoc(GameContext context)
    {
        var result = _locations.GetCardLocs(context);

        return _identifier switch
        {
            "bottom" => result[^1],
            "top" => result[0],
            _ => result[_node.GetInt(context)]
        };
    }
}