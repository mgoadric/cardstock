using CardStock.FreezeFrame.Reference;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardStorageVarNode(string key) : CardLocNode
{
    private readonly string _key = key;

    public CardLocReference CardLoc(GameContext context)
    {
        var temp = context.GetVariable(_key);

        return temp switch
        {
            CardLocReference refer => refer,
            List<Card> cards => FromList(cards),
            _ => throw new InvalidOperationException("Cannot storage var node of something type " + temp.GetType())
        };
    }

    public CardLocReference FromList(List<Card> cards)
    {
        var fancy = new VirtualCardLocReference(cards)
        {
#if DEBUGGING
            name = _key + "WEIRD",
#endif
        };
        return fancy;
    }


}