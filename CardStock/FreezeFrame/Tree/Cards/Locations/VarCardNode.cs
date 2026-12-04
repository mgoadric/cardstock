using CardStock.FreezeFrame.Reference;
using System.Diagnostics;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class VarCardNode(string key) : CardLocNode
{
    private readonly string _key = key;

    public CardLocReference CardLoc(GameContext context)
    {
        var ret = context.GetVariable(_key);

        return ret switch
        {
            CardLocReference loc => GetShadowCopy(loc),
            Card c => GetCardLocCard(c),
            List<Card> clist => GetListCopy(clist),
            _ => throw new InvalidOperationException("Cannot be something other than mentioned 3 in VarCardNode!")
        };
    }

    private CardLocReference GetShadowCopy(CardLocReference loc)
    {
        Debug.WriteLine("Are We Here??");
        if (loc.locIdentifier != CardLocTypes.UNDEFINED)
        {
            return loc.ShallowCopy();
        }

        return loc.ShallowCopy();
    }

    private CardLocReference GetCardLocCard(Card c)
    {
        CardCollection cardl = c.Owner.ShallowCopy();
        BaseCardLocReference clr = new()
        {
            cardList = cardl,
#if DEBUGGING
            name = "manufactured variable" 
#endif
        };
        clr.SetLocId(c);

        return clr;
    }

    private CardLocReference GetListCopy(List<Card> clist)
    {
        var cctemp = new CardCollection(CCType.VIRTUAL);

        foreach (var cc in clist)
        {
            cctemp.Add(cc);
        }
        return new BaseCardLocReference()
        {
            cardList = cctemp,
#if DEBUGGING
            name = "{cardvar}"
#endif
        };
    }
}