using CardStock.FreezeFrame.Reference;
using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardMaxLocationNode(PointStorageNode scoring, CardLocNode collection) : CardLocNode
{
    private readonly PointStorageNode _scoring = scoring;
    private readonly CardLocNode _collection = collection;
    public CardLocReference CardLoc(GameContext context)
    {
        var scoring = _scoring.GetStorage(context).Get();
        var coll = _collection.CardLoc(context);
        var cards = coll.AllCards();
        var max = -1;

        if (cards.Count == 0)
        {
            Console.WriteLine("Can't find the max of an empty CardCollection.");
            Console.WriteLine(coll);
            throw new InvalidOperationException();
        }


        Card maxCard = cards[cards.Count - 1];
        foreach (var c in cards)
        {
            int score = scoring.GetScore(c);

            if (score > max || (score == max && context.GetRandom().Next(0, 2) == 0))
            {
                max = scoring.GetScore(c);
                maxCard = c;
            }
        }

        Debug.WriteLine("MAX:" + maxCard);
        List<int> lst = [maxCard.uid];

        var fancy = new VirtualCardLocReference(context.Game().cardSource, lst)
        {
            locIdentifier = CardLocTypes.TOP,
#if DEBUGGING
            name = coll.name + "{MAX}"
#endif
        };
        return fancy;
    }
}