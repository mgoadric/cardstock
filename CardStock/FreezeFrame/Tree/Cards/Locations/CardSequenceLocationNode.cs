using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardSequenceLocationNode(CardLocNode location, IntNode count, bool top) : CardLocNode
{
    private readonly CardLocNode _location = location;
    private readonly IntNode _count = count;
    private readonly bool _top = top;

    public CardLocReference CardLoc(GameContext context)
    {
        var locs = _location.CardLoc(context);
        var count = _count.GetInt(context);
        List<Card> temp = new(count * 2);

        for (int i = 0; i < count; i++)
        {
            if (_top)
            {
                temp.Add(locs.AllCards().ElementAt(locs.Count() - i - 1));
            }
            else
            {
                temp.Add(locs.AllCards().ElementAt(i));
            }
        }

        if (_top)
        {
            for (int i = 0; i < count; i++)
            {
                temp.Add(locs.AllCards().ElementAt(locs.Count() - i - 1));
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                temp.Add(locs.AllCards().ElementAt(i));
            }
        }

        var fancy = new VirtualCardLocReference(temp)
        {
#if DEBUGGING
            name = "{SEQUENCE OF " + count + "}",
#endif
        };

        return fancy;
    }
}