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
        var max = -1;

        if (!coll.AllCards().Any())
        {
            Console.WriteLine("Can't find the max of an empty CardCollection.");
            Console.WriteLine(coll);
            throw new InvalidOperationException();
        }


        Card maxCard = coll.cardList.Peek();
        foreach (var c in coll.AllCards())
        {
            int score = scoring.GetScore(c);

            if (score > max || (score == max && context.GetRandom().Next(0, 2) == 0))
            {
                max = scoring.GetScore(c);
                maxCard = c;
            }
        }

        Debug.WriteLine("MAX:" + maxCard);
        var lst = new CardCollection(CCType.VIRTUAL);
        lst.Add(maxCard);

        var fancy = new BaseCardLocReference()
        {
            cardList = lst,
            locIdentifier = CardLocTypes.TOP,
#if DEBUGGING
            name = coll.name + "{MAX}"
#endif
        };
        return fancy;
    }
}