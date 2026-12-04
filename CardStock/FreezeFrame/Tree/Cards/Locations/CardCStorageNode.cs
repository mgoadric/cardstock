using CardStock.FreezeFrame.Reference;
using CardStock.FreezeFrame.Tree.Numbers;

namespace CardStock.FreezeFrame.Tree.Cards.Locations;

public class CardCStorageNode(CardLocNode location, IntNode? intNode, CardLocTypes resort) : CardLocNode
{
    private readonly CardLocNode _location = location;
    private readonly IntNode? _int = intNode;
    private readonly CardLocTypes _resort = resort;
    public CardLocReference CardLoc(GameContext context)
    {
        var loc = _location.CardLoc(context);

        if (_int is not null)
        {
            var fancy = new BaseCardLocReference()
            {
                cardList = loc.cardList,
                locIdentifier = CardLocTypes.NUMBER,
                locid = _int.GetInt(context),
#if DEBUGGING
                name = loc.name
#endif
            };

            return fancy;
        }
        else
        {
            var fancy = new BaseCardLocReference()
            {
                cardList = loc.cardList,
                locIdentifier = _resort,
#if DEBUGGING
                name = loc.name
#endif
            };

            return fancy;
        }
    }
}