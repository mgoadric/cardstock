using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardLocUnionNode(CardLocsNode locations) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference CardLoc(GameContext context)
    {
        string name = "";

        var allLocs = _locations.GetCardLocs(context);

        CardCollection temp = new(CCType.VIRTUAL);
        foreach (var locs in allLocs)
        {
            name += locs.name + " ";
            foreach (var card in locs.cardList.AllCards())
            {
                temp.Add(card);  // TODO Should this check for duplicates???
            }
        }
        name = name[..^1];

        var fancy = new CardLocReference()
        {
            cardList = temp,
            name = name + "{UNION}"
        };

        return fancy;
    }
}