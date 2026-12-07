namespace CardStock.FreezeFrame.Tree.Cards.Storage;

public class CardCStorageCollectionVarNode(string key) : CardLocsNode
{
    private readonly string _key = key;
    public CardLocReference[] GetCardLocs(GameContext context)
    {
        var temp = context.GetVariable(_key);
        if (temp is List<CardLocReference> csc)
        {
            return [.. csc];
        }
        else
        {
            Console.WriteLine("Error, " + _key + " is not a CardStorageCollection, type is: " + temp.GetType());
            throw new NotImplementedException();
        }
    }
}