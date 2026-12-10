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
            Card c => GetCardLocCard(context.Game().cardSource, c),
            CardView view => GetListCopy(view.Source, view.CopyIds()),
            List<Card> clist => GetListCopy(context.Game().cardSource, clist.ConvertAll(c => c.uid)),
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

    private static CardLocReference GetCardLocCard(CardSource source, Card c)
    {
        CardCollection cardl = source.LocationOf(c).ShallowCopy();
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

    private static CardLocReference GetListCopy(CardSource source, List<int> ids)
    {
        return new VirtualCardLocReference(source, ids)
        {
#if DEBUGGING
            name = "{cardvar}"
#endif
        };
    }
}