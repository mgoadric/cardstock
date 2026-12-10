using System.Diagnostics;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Reference;

public class BaseCardLocReference : CardLocReference
{
    public required CardCollection cardList { get; init; }
    public CCType type => cardList.type;
    public CardSource source => cardList.source;
    // Can't remember why we need the default -1 here...
    public CardLocTypes locIdentifier { get; set; } = CardLocTypes.UNDEFINED;
    public int locid { get; set; }

#if DEBUGGING
    public required string name { get; init; }
#endif

    public CardLocReference ShallowCopy()
    {
        return new BaseCardLocReference()
        {
            cardList = cardList.ShallowCopy(),
            locIdentifier = locIdentifier,
            locid = locid,
#if DEBUGGING
            name = name + " - Copy",
#endif
        };
    }

    public void Add(Card c)
    {
        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                cardList.Add(c);
                break;
            case CardLocTypes.BOTTOM:
                cardList.AddBottom(c);
                break;
            case CardLocTypes.UNDEFINED:
                // SHOULD THIS THROW EXCEPTION INSTEAD?
                Console.WriteLine("Adding to a -1 loc ref");
                throw new Exception();
            default:
                cardList.Add(c, locid);
                break;
        }
    }

    public int Count()
    {
        return cardList.Count;
    }

    public CardView AllCards()
    {
        return cardList.AllCards();
    }

    public IEnumerable<object> BoxedCards() => cardList.BoxedCards();

    public Card Get()
    {
        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                if (cardList.Count == 0)
                {
#if DEBUGGING
                    Console.Write(name + " is empty??");
#else
                    Console.WriteLine("card list is empty??");
#endif
                }
                return cardList.Peek();
            case CardLocTypes.BOTTOM:
                // Matches the old enumerator behaviour: null when empty.
                return cardList.Count == 0 ? null! : cardList.Get(0);
            case CardLocTypes.NUMBER:
                return cardList.Get(locid);
            default:
                Console.WriteLine("Getting from a -1 loc ref");
                // SHOULD THIS THROW EXCEPTION INSTEAD?
                throw new Exception();
        }
    }

    public Card SimpleRemove()
    {
        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                return cardList.Remove();
            case CardLocTypes.BOTTOM:
                return cardList.RemoveAt(0);
            case CardLocTypes.NUMBER:
                return cardList.RemoveAt(locid);
            default:
                Console.WriteLine("Getting from a -1 loc ref");
                // SHOULD THIS THROW EXCEPTION INSTEAD?
                throw new Exception();
        }
    }

    public void VirtualRemove(Card card)
    {
        if (cardList.type == CCType.VIRTUAL)
        {
            Debug.WriteLine("Removing from Virtual...");
            source.LocationOf(card).Remove(card); // where was it removed from? How do we save this for undo?
        }
    }

    public Card Remove()
    {
        Card card = SimpleRemove();
        VirtualRemove(card);
        return card;
    }

    public void SetLocId(Card c)
    {
        int idx = cardList.IndexOf(c);
        if (idx >= 0)
        {
            locIdentifier = CardLocTypes.NUMBER;
            locid = idx;
        }
    }

    public override string ToString()
    {
        return cardList + " " + locIdentifier + ":" + locid;
    }

    public string ToOutputString()
    {
        return cardList.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (obj is CardLocReference other)
        {
            return Get().Equals(other.Get());
        }
        return false;
    }
}
