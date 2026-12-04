using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStoragePartitionNode(CardLocsNode locations, StringNode _key) : CardLocsNode
{
    private readonly CardLocsNode _locations = locations;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var allLocs = _locations.GetCardLocs(context);

        // Splitting on a card attribute?
        var partition = new Dictionary<string, CardCollection>();
        int count = 0;

        string attrKey = _key.GetString(context);

        foreach (var stor in allLocs)
        {
            foreach (var card in stor.AllCards())
            {
                var attr = card.ReadAttribute(attrKey);
                if (!partition.TryGetValue(attr, out CardCollection? value))
                {
                    value = new CardCollection(CCType.VIRTUAL);
                    partition[attr] = value;
                    count++;
                }

                value.Add(card);
            }
        }

        // Make new lists
        var returnList = new CardLocReference[count];
        count = 0;
        foreach (KeyValuePair<string, CardCollection> kvp in partition)
        {
            returnList[count] = new BaseCardLocReference()
            {
                cardList = kvp.Value,
#if DEBUGGING
                name = "{partition}" + "{part: " + kvp.Key + "}"
#endif
            };
            count++;
        }
        return returnList;
    }
}