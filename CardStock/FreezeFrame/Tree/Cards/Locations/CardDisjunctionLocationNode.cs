using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardDisjunctionLocationNode(CardLocsNode locations) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference CardLoc(GameContext context)
    {
#if DEBUGGING
        string name = "";
#endif

        var allLocs = _locations.GetCardLocs(context);

        Dictionary<Card, int> cardCount = [];
        foreach (var locs in allLocs)
        {
#if DEBUGGING
            name += locs.name + " ";
#endif
            foreach (var card in locs.AllCards())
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
            if (kvp.Value == 1)
            {
                temp.Add(kvp.Key);
            }
        }
#if DEBUGGING
        name = name[..^1];
#endif

        var fancy = new BaseCardLocReference()
        {
            cardList = temp,
#if DEBUGGING
            name = name + "{DISJUNCTION}"
#endif
        };

        return fancy;
    }
}