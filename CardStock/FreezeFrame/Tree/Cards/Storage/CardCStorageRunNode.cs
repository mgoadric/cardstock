using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageRunNode(CardLocNode location, PointStorageNode points, IntNode minSize, string mode) : CardLocsNode
{
    private readonly CardLocNode _location = location;
    private readonly PointStorageNode _points = points;
    private readonly IntNode _minSize = minSize;
    private readonly string _mode = mode;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var locs = _location.CardLoc(context);
        var points = _points.GetStorage(context);
        var scoring = points.Get();
        int minSize = _minSize.GetInt(context);

        var returnList = new List<CardLocReference>();
        var cards = locs.AllCards();
        var source = cards.Source;
        var sortcards = cards.IdsToArray();
        // same comparison as CardComparer (score difference), on uids
        Array.Sort(sortcards, Comparer<int>.Create((a, b) => scoring.GetScore(source[a]) - scoring.GetScore(source[b])));

        bool all = _mode == "all";
        bool largest = _mode == "largest";

        var current = new List<List<int>>(4)
        {
            new() { sortcards[0] }
        };

        for (int j = 1; j < sortcards.Length; j++)
        {
            int card = sortcards[j];
            int previous = sortcards[j - 1];

            int score = scoring.GetScore(source[card]);
            int previousScore = scoring.GetScore(source[previous]);

            if (score == previousScore)
            {
                int currentCount = current.Count;

                for (int i = 0; i < currentCount; i++)
                {
                    var c = current[i];

                    if (c[^1] != previous)
                        continue;

                    var other = new List<int>(c);
                    other[^1] = card;
                    current.Add(other);
                }
            }
            else if (score == previousScore + 1)
            {
                if (all)
                {
                    for (int i = 0; i < current.Count; i++)
                    {
                        var c = current[i];

                        if (c.Count < minSize)
                            continue;

                        returnList.Add(new VirtualCardLocReference(source, c)
                        {
#if DEBUGGING
                            name = "{all runs}" + j
#endif
                        });
                    }
                }

                for (int i = 0; i < current.Count; i++)
                    current[i].Add(card);
            }
            else
            {
                for (int i = 0; i < current.Count; i++)
                {
                    var c = current[i];

                    if (c.Count < minSize)
                        continue;

                    returnList.Add(new VirtualCardLocReference(source, c)
                    {
#if DEBUGGING
                        name = "{all runs}" + j
#endif
                    });
                }

                current.Clear();

                if (largest)
                {
                    current.Add([card]);
                }
            }

            if (all)
            {
                current.Add([card]);
            }
        }

        for (int i = 0; i < current.Count; i++)
        {
            var c = current[i];

            if (c.Count < minSize)
                continue;

            returnList.Add(new VirtualCardLocReference(source, c)
            {
#if DEBUGGING
                name = "{all runs end}"
#endif
            });
        }

        return returnList.ToArray();
    }
}