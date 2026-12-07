using System.Diagnostics;
using CardStock.FreezeFrame.Tree.Cards;

namespace CardStock.FreezeFrame.Tree.Strings;

public class StringCardAttNode(StringNode key, CardLocNode card) : StringNode
{
    private readonly CardLocNode _card = card;
    private readonly StringNode _key = key;
    public string GetString(GameContext context)
    {
        var loc = _card.CardLoc(context);

        if (loc.cardList.Count > 0)
        {
            var key = _key.GetString(context);
            var card = loc.Get();

            if (card is not null)
            {
                Debug.WriteLine("Att2 is " + card.ReadAttribute(key));
                return card.ReadAttribute(key);
            }
        }
        Debug.WriteLine("Empty Attribute, no cards found");

        return "";
    }
}