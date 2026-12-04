using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardLocUnionNode(CardLocsNode locations) : CardLocNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference CardLoc(GameContext context)
    {
#if DEBUGGING
        string name = "";
#endif

        var allLocs = _locations.GetCardLocs(context);

        CardCollection temp = new(CCType.VIRTUAL);
        foreach (var locs in allLocs)
        {
#if DEBUGGING
            name += locs.name + " ";
#endif

            foreach (var card in locs.AllCards())
            {
                temp.Add(card);  // TODO Should this check for duplicates???
            }
        }

#if DEBUGGING
        name = name[..^1];
#endif

        var fancy = new BaseCardLocReference()
        {
            cardList = temp,
#if DEBUGGING
            name = name + "{UNION}"
#endif
        };

        return fancy;
    }
}