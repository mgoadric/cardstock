namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardListCStorageNode(CardLocNode[] locations) : CardLocsNode
{
    private readonly CardLocNode[] _locations = locations;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var allLocs = new CardLocReference[_locations.Length];
        
        for (int i = 0; i < _locations.Length; i++)
        {
            allLocs[i] = _locations[i].CardLoc(context);
        }

        return allLocs;
    }
}