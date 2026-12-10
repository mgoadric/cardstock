using CardStock.FreezeFrame.Reference;
using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardRunSequenceLocationNode(CardLocNode location, PointStorageNode points, IntNode minSize, bool bottom) : CardLocNode
{
    private readonly CardLocNode _location = location;
    private readonly PointStorageNode _points = points;
    private readonly IntNode _minSize = minSize;
    private readonly bool _bottom = bottom;
    
    public CardLocReference CardLoc(GameContext context)
    {
        var locs = _location.CardLoc(context);
        var points = _points.GetStorage(context);
        var scoring = points.Get();

        int minSize = _minSize.GetInt(context);
        var cards = locs.AllCards();
        var source = cards.Source;
        var allCards = cards.IdsToArray();
        int numcards = allCards.Length;

        List<int> best = [];

        // i want to change card comparer, but im scared
        var comp = Comparer<int>.Create((a, b) => scoring.GetScore(source[a]) - scoring.GetScore(source[b]));

        for (int i = minSize; i < numcards + 1; i++)
        {
            var sortcards = allCards[(numcards - i)..];

            if (_bottom)
            {
                sortcards = allCards[..i];
            }

            Array.Sort(sortcards, comp);
            List<int> current = [sortcards[0]];
            bool complete = true;

            for (int j = 0; j < sortcards.Length; j++)
            {
                int card = sortcards[j];

                if (j != 0)
                {
                    if (scoring.GetScore(source[card]) == 1 + scoring.GetScore(source[sortcards[j - 1]]))
                    {
                        current.Add(card);
                    }
                    else
                    {
                        current.Clear();
                        complete = false;
                        break;
                    }
                }
            }

            if (complete)
            {
                best = current;
                Debug.WriteLine("Found a run!");
            }
        }
        var fancy = new VirtualCardLocReference(context.Game().cardSource, best)
        {
#if DEBUGGING
            name = "{run sequence " + (_bottom ? "bottom" : "top") + "}",
#endif
        };
        return fancy;
    }
}