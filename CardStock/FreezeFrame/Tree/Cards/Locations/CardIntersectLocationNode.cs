using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardIntersectLocationNode(CardLocsNode locations, int length) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    private readonly int _length = length;

    public CardLocReference CardLoc(GameContext context)
    {
        string name = "";
        var allLocs = _locations.GetCardLocs(context);

        Dictionary<Card, int> cardCount = [];
        foreach (var locs in allLocs)
        {
            name += locs.name + " ";
            foreach (var card in locs.cardList.AllCards())
            {
                if (cardCount.ContainsKey(card))
                {
                    cardCount[card] += 1;
                }
                else
                {
                    cardCount[card] = 1;
                }
            }
        }

        CardCollection temp = new(CCType.VIRTUAL);

        foreach (KeyValuePair<Card, int> kvp in cardCount)
        {
            if (kvp.Value == _length)
            {
                temp.Add(kvp.Key);
            }
        }
        name = name[..^1];

        var fancy = new CardLocReference()
        {
            cardList = temp,
            name = name + "{INTERSECTION}"
        };
        return fancy;
    }
}