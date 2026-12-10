using System.Numerics;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Reference;

public sealed class SubsetCardLocReference : CardLocReference
{
    private readonly SubsetCardLocReference _root;
    private readonly CardSource _source;
    private readonly int[] _uids;
    private readonly uint _mask;

    private List<int>? _list;
    private CardCollection? _cardList;

    public SubsetCardLocReference(CardSource source, int[] uids, uint mask)
    {
        _root = this;
        _source = source;
        _uids = uids;
        _mask = mask;
    }

    private SubsetCardLocReference(SubsetCardLocReference root)
    {
        _root = root;
        _source = root._source;
        _uids = root._uids;
        _mask = root._mask;
    }

    public CardCollection cardList => _root._cardList ??= new CardCollection(CCType.VIRTUAL, _source, GetIds());
    public CCType type => CCType.VIRTUAL;
    public CardSource source => _source;
    public CardLocTypes locIdentifier { get; set; } = CardLocTypes.UNDEFINED;
    public int locid { get; set; }

#if DEBUGGING
    public required string name { get; init; }
#endif

    private List<int> GetIds()
    {
        return _root._list ??= new CardView(_source, _uids, _mask).CopyIds();
    }

    private CardView View()
    {
        if (_root._list is not null)
        {
            return new CardView(_source, _root._list);
        }
        else
        {
            return new CardView(_source, _uids, _mask);
        }
    }

    public CardLocReference ShallowCopy()
    {
        return new SubsetCardLocReference(_root)
        {
            locIdentifier = locIdentifier,
            locid = locid,
#if DEBUGGING
            name = name + " - Copy",
#endif
        };
    }

    public int Count() => _root._list?.Count ?? BitOperations.PopCount(_mask);

    public CardView AllCards() => View();

    public IEnumerable<object> BoxedCards() => View();

    public Card Get()
    {
        var list = _root._list;

        if (list is not null)
        {
            return locIdentifier switch
            {
                CardLocTypes.TOP => _source[list[^1]],
                CardLocTypes.BOTTOM => list.Count == 0 ? null! : _source[list[0]],
                CardLocTypes.NUMBER => _source[list[locid]],
                _ => throw new InvalidOperationException("Getting from an UNDEFINED subset loc ref"),
            };
        }

        return locIdentifier switch
        {
            CardLocTypes.TOP => _mask == 0
                ? throw new InvalidOperationException("Getting TOP of an empty subset")
                : _source[_uids[31 - BitOperations.LeadingZeroCount(_mask)]],
            CardLocTypes.BOTTOM => _mask == 0 ? null! : _source[_uids[BitOperations.TrailingZeroCount(_mask)]],
            CardLocTypes.NUMBER => View()[locid],
            _ => throw new InvalidOperationException("Getting from an UNDEFINED subset loc ref"),
        };
    }

    public void Add(Card c)
    {
        var list = GetIds();

        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                list.Add(c.uid);
                break;
            case CardLocTypes.BOTTOM:
                list.Insert(0, c.uid);
                break;
            case CardLocTypes.NUMBER:
                list.Insert(locid, c.uid);
                break;
            default:
                throw new InvalidOperationException("Adding to an UNDEFINED subset loc ref");
        }
    }

    public Card SimpleRemove()
    {
        var list = GetIds();

        int idx = locIdentifier switch
        {
            CardLocTypes.TOP => list.Count - 1,
            CardLocTypes.BOTTOM => 0,
            CardLocTypes.NUMBER => locid,
            _ => throw new InvalidOperationException("Removing from an UNDEFINED subset loc ref"),
        };

        int uid = list[idx];
        list.RemoveAt(idx);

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
        int idx = 0;
        foreach (int uid in View().Ids())
        {
            if (uid == c.uid)
            {
                locIdentifier = CardLocTypes.NUMBER;
                locid = idx;
                return;
            }
            idx++;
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
