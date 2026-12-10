using CardStock.FreezeFrame.Reference;
using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Storage;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;


public class CardMinLocationNode(PointStorageNode scoring, CardLocNode collection) : CardLocNode
{
    private readonly PointStorageNode _scoring = scoring;
    private readonly CardLocNode _collection = collection;

    public CardLocReference CardLoc(GameContext context)
    {
        var scoring = _scoring.GetStorage(context).Get();
        var coll = _collection.CardLoc(context);
        var cards = coll.AllCards();
        var min = int.MaxValue;

        if (cards.Count == 0)
        {
            Console.WriteLine("Can't find the min of an empty CardCollection.");
            Console.WriteLine(coll);
            throw new InvalidOperationException();
        }


        Card minCard = cards[cards.Count - 1];
        foreach (var c in cards)
        {
            int score = scoring.GetScore(c);

            if (score < min || (score == min && context.GetRandom().Next(0, 2) == 0))
            {
                min = score;
                minCard = c;
            }
        }

        Debug.WriteLine("MIN:" + minCard);
        List<int> lst = [minCard.uid];

        var fancy = new VirtualCardLocReference(context.Game().cardSource, lst)
        {
            locIdentifier = CardLocTypes.TOP,
#if DEBUGGING
            name = coll.name + "{MIN}"
#endif
        };
        return fancy;
    }
}