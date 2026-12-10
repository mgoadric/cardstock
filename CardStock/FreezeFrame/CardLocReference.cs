using CardStock.CardEngine;

namespace CardStock.FreezeFrame;

public enum CardLocTypes
{
    TOP, BOTTOM, UNDEFINED, NUMBER
}

public interface CardLocReference
{
    CardCollection cardList { get; }
    // source of all cards
    CardSource source { get; }
    // public type, to allow virtual to say its virtual without collection
    CCType type { get; }
    CardLocTypes locIdentifier { get; }
    int locid { get; }

#if DEBUGGING
    string name { get; }
#endif
    int Count();

    // a way to view cards without allocating a list
    CardView AllCards();
    IEnumerable<object> BoxedCards();

    void Add(Card c);
    Card Get();
    Card SimpleRemove();
    Card Remove();
    void SetLocId(Card c);
    CardLocReference ShallowCopy();
    string ToOutputString();
}
