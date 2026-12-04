using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Reference;

public class VirtualCardLocReference(List<Card> cards) : CardLocReference
{
    private readonly List<Card> _cards = cards;
    private CardCollection? _cardList;

    public CardCollection cardList => _cardList ??= new CardCollection(CCType.VIRTUAL, _cards);
    public CardLocTypes locIdentifier { get; set; } = CardLocTypes.UNDEFINED;
    public int locid { get; set; }

#if DEBUGGING
    public required string name { get; init; }
#endif

    public CardLocReference ShallowCopy()
    {
        return new VirtualCardLocReference(_cards)
        {
            _cardList = _cardList,
            locIdentifier = locIdentifier,
            locid = locid,
#if DEBUGGING
            name = name + " - Copy",
#endif
        };
    }

    public int Count() => _cards.Count;

    public IEnumerable<Card> AllCards() => _cards;

    public void Add(Card c)
    {
        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                _cards.Add(c);
                break;
            case CardLocTypes.BOTTOM:
                _cards.Insert(0, c);
                break;
            case CardLocTypes.NUMBER:
                _cards.Insert(locid, c);
                break;
            default:
                throw new InvalidOperationException("Adding to an UNDEFINED virtual loc ref");
        }
    }

    public Card Get()
    {
        return locIdentifier switch
        {
            CardLocTypes.TOP => _cards[^1],
            CardLocTypes.BOTTOM => _cards.Count == 0 ? null! : _cards[0],
            CardLocTypes.NUMBER => _cards[locid],
            _ => throw new InvalidOperationException("Getting from an UNDEFINED virtual loc ref"),
        };
    }

    public Card SimpleRemove()
    {
        int idx = locIdentifier switch
        {
            CardLocTypes.TOP => _cards.Count - 1,
            CardLocTypes.BOTTOM => 0,
            CardLocTypes.NUMBER => locid,
            _ => throw new InvalidOperationException("Removing from an UNDEFINED virtual loc ref"),
        };
        Card card = _cards[idx];
        _cards.RemoveAt(idx);
        return card;
    }

    public Card Remove()
    {
        Card card = SimpleRemove();
        card.Owner.Remove(card);
        return card;
    }

    public void SetLocId(Card c)
    {
        int idx = _cards.IndexOf(c);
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
