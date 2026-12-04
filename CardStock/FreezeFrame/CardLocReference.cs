using CardStock.CardEngine;

namespace CardStock.FreezeFrame;

public enum CardLocTypes
{
    TOP, BOTTOM, UNDEFINED, NUMBER
}

public interface CardLocReference
{
    CardCollection cardList { get; }
    CardLocTypes locIdentifier { get; }
    int locid { get; }

#if DEBUGGING
    string name { get; }
#endif
    int Count();

    IEnumerable<Card> AllCards();

    void Add(Card c);
    Card Get();
    Card SimpleRemove();
    Card Remove();
    void SetLocId(Card c);
    CardLocReference ShallowCopy();
    string ToOutputString();
}
