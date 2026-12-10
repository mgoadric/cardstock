using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Reference;

public class VirtualCardLocReference(CardSource source, List<int> ids) : CardLocReference
{
    private readonly CardSource _source = source;
    private readonly List<int> _ids = ids;
    private CardCollection? _cardList;
    private IEnumerable<object>? _boxed;

    public CardCollection cardList => _cardList ??= new CardCollection(CCType.VIRTUAL, _source, _ids);
    public CCType type => CCType.VIRTUAL;
    public CardSource source => _source;
    public CardLocTypes locIdentifier { get; set; } = CardLocTypes.UNDEFINED;
    public int locid { get; set; }

#if DEBUGGING
    public required string name { get; init; }
#endif

    public CardLocReference ShallowCopy()
    {
        return new VirtualCardLocReference(_source, _ids)
        {
            _cardList = _cardList,
            locIdentifier = locIdentifier,
            locid = locid,
#if DEBUGGING
            name = name + " - Copy",
#endif
        };
    }

    public int Count() => _ids.Count;

    public CardView AllCards() => new(_source, _ids);

    public IEnumerable<object> BoxedCards() => _boxed ??= AllCards();

    public void Add(Card c)
    {
        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                _ids.Add(c.uid);
                break;
            case CardLocTypes.BOTTOM:
                _ids.Insert(0, c.uid);
                break;
            case CardLocTypes.NUMBER:
                _ids.Insert(locid, c.uid);
                break;
            default:
                throw new InvalidOperationException("Adding to an UNDEFINED virtual loc ref");
        }
    }

    public Card Get()
    {
        return locIdentifier switch
        {
            CardLocTypes.TOP => _source[_ids[^1]],
            CardLocTypes.BOTTOM => _ids.Count == 0 ? null! : _source[_ids[0]],
            CardLocTypes.NUMBER => _source[_ids[locid]],
            _ => throw new InvalidOperationException("Getting from an UNDEFINED virtual loc ref"),
        };
    }

    public Card SimpleRemove()
    {
        int idx = locIdentifier switch
        {
            CardLocTypes.TOP => _ids.Count - 1,
            CardLocTypes.BOTTOM => 0,
            CardLocTypes.NUMBER => locid,
            _ => throw new InvalidOperationException("Removing from an UNDEFINED virtual loc ref"),
        };
        int uid = _ids[idx];
        _ids.RemoveAt(idx);
        return _source[uid];
    }

    public Card Remove()
    {
        Card card = SimpleRemove();
        _source.LocationOf(card).Remove(card);
        return card;
    }

    public void SetLocId(Card c)
    {
        int idx = _ids.IndexOf(c.uid);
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

    public override int GetHashCode() => base.GetHashCode();
}
