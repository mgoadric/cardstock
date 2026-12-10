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
            CardView view => FromIds(view.Source, view.IdList ?? view.CopyIds()),
            List<Card> cards => FromIds(context.Game().cardSource, cards.ConvertAll(c => c.uid)),
            _ => throw new InvalidOperationException("Cannot storage var node of something type " + temp.GetType())
        };
    }

    public CardLocReference FromIds(CardSource source, List<int> ids)
    {
        var fancy = new VirtualCardLocReference(source, ids)
        {
#if DEBUGGING
            name = _key + "WEIRD",
#endif
        };
        return fancy;
    }


}