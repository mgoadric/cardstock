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
        var partition = new Dictionary<string, List<Card>>();
        int count = 0;

        string attrKey = _key.GetString(context);

        foreach (var stor in allLocs)
        {
            foreach (var card in stor.AllCards())
            {
                var attr = card.ReadAttribute(attrKey);
                if (!partition.TryGetValue(attr, out List<Card>? value))
                {
                    value = [];
                    partition[attr] = value;
                    count++;
                }

                value.Add(card);
            }
        }

        // Make new lists
        var returnList = new CardLocReference[count];
        count = 0;
        foreach (KeyValuePair<string, List<Card>> kvp in partition)
        {
            returnList[count] = new VirtualCardLocReference(kvp.Value)
            {
#if DEBUGGING
                name = "{partition}" + "{part: " + kvp.Key + "}"
#endif
            };
            count++;
        }
        return returnList;
    }
}