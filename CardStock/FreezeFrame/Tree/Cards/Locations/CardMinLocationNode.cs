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
        var min = int.MaxValue;

        if (!coll.AllCards().Any())
        {
            Console.WriteLine("Can't find the min of an empty CardCollection.");
            Console.WriteLine(coll);
            throw new InvalidOperationException();
        }


        Card minCard = coll.cardList.Peek();
        foreach (var c in coll.AllCards())
        {
            int score = scoring.GetScore(c);

            if (score < min || (score == min && context.GetRandom().Next(0, 2) == 0))
            {
                min = score;
                minCard = c;
            }
        }

        Debug.WriteLine("MIN:" + minCard);
        var lst = new CardCollection(CCType.VIRTUAL);
        lst.Add(minCard);

        var fancy = new BaseCardLocReference()
        {
            cardList = lst,
            locIdentifier = CardLocTypes.TOP,
#if DEBUGGING
            name = coll.name + "{MIN}"
#endif
        };
        return fancy;
    }
}