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
        var sortcards = locs.AllCards().ToArray();
        Array.Sort(sortcards, new CardComparer()
        {
            scoring = points.Get(),
        });

        bool all = _mode == "all";
        bool largest = _mode == "largest";

        var current = new List<CardCollection>(4)
                {
                    new(CCType.VIRTUAL)
                };

        current[0].Add(sortcards[0]);

        for (int j = 1; j < sortcards.Length; j++)
        {
            Card card = sortcards[j];
            Card previous = sortcards[j - 1];

            int score = scoring.GetScore(card);
            int previousScore = scoring.GetScore(previous);

            if (score == previousScore)
            {
                int currentCount = current.Count;

                for (int i = 0; i < currentCount; i++)
                {
                    var c = current[i];

                    if (c.Peek() != previous)
                        continue;

                    var other = c.DeepCopy();
                    other.Remove();
                    other.Add(card);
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

                        returnList.Add(new BaseCardLocReference
                        {
                            cardList = c.DeepCopy(),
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

                    returnList.Add(new BaseCardLocReference
                    {
                        cardList = c,
#if DEBUGGING
                        name = "{all runs}" + j
#endif
                    });
                }

                current.Clear();

                if (largest)
                {
                    var collection = new CardCollection(CCType.VIRTUAL);
                    collection.Add(card);
                    current.Add(collection);
                }
            }

            if (all)
            {
                var collection = new CardCollection(CCType.VIRTUAL);
                collection.Add(card);
                current.Add(collection);
            }
        }

        for (int i = 0; i < current.Count; i++)
        {
            var c = current[i];

            if (c.Count < minSize)
                continue;

            returnList.Add(new BaseCardLocReference
            {
                cardList = c,
#if DEBUGGING
                name = "{all runs end}"
#endif
            });
        }

        return returnList.ToArray();
    }
}