using System.Numerics;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Reference;

public sealed class SubsetCardLocReference : CardLocReference
{
    private readonly SubsetCardLocReference _root;
    private readonly Card[] _source;
    private readonly uint _mask;

    private List<Card>? _list;
    private CardCollection? _cardList;

    public SubsetCardLocReference(Card[] source, uint mask)
    {
        _root = this;
        _source = source;
        _mask = mask;
    }

    private SubsetCardLocReference(SubsetCardLocReference root)
    {
        _root = root;
        _source = root._source;
        _mask = root._mask;
    }

    public CardCollection cardList
    {
        get
        {
            // init if neccesary
            if (_root._cardList == null)
            {
                _root._cardList = new CardCollection(CCType.VIRTUAL, GetCards());
            }

            return _root._cardList;
        }
    }
    public CardLocTypes locIdentifier { get; set; } = CardLocTypes.UNDEFINED;
    public int locid { get; set; }

#if DEBUGGING
    public required string name { get; init; }
#endif

    private List<Card> GetCards()
    {
        var root = _root;

        if (root._list is null)
        {
            var list = new List<Card>(BitOperations.PopCount(_mask));

            for (uint m = _mask; m != 0; m &= m - 1)
            {
                list.Add(_source[BitOperations.TrailingZeroCount(m)]);
            }

            root._list = list;
        }

        return root._list;
    }

    // enumerate clean style
    private IEnumerable<Card> EnumerateMask()
    {
        for (uint m = _mask; m != 0; m &= m - 1)
        {
            yield return _source[BitOperations.TrailingZeroCount(m)];
        }
    }

    private int NthSourceIndex(int n)
    {
        uint m = _mask;

        for (int i = 0; i < n; i++)
        {
            m &= m - 1;
        }
        if (m == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n));
        }

        return BitOperations.TrailingZeroCount(m);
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

    public IEnumerable<Card> AllCards() => _root._list ?? EnumerateMask();

    public Card Get()
    {
        var list = _root._list;

        if (list is not null)
        {
            return locIdentifier switch
            {
                CardLocTypes.TOP => list[^1],
                CardLocTypes.BOTTOM => list.Count == 0 ? null! : list[0],
                CardLocTypes.NUMBER => list[locid],
                _ => throw new InvalidOperationException("Getting from an UNDEFINED subset loc ref"),
            };
        }

        return locIdentifier switch
        {
            CardLocTypes.TOP => _mask == 0
                ? throw new InvalidOperationException("Getting TOP of an empty subset")
                : _source[31 - BitOperations.LeadingZeroCount(_mask)],
            CardLocTypes.BOTTOM => _mask == 0 ? null! : _source[BitOperations.TrailingZeroCount(_mask)],
            CardLocTypes.NUMBER => _source[NthSourceIndex(locid)],
            _ => throw new InvalidOperationException("Getting from an UNDEFINED subset loc ref"),
        };
    }

    public void Add(Card c)
    {
        var list = GetCards();

        switch (locIdentifier)
        {
            case CardLocTypes.TOP:
                list.Add(c);
                break;
            case CardLocTypes.BOTTOM:
                list.Insert(0, c);
                break;
            case CardLocTypes.NUMBER:
                list.Insert(locid, c);
                break;
            default:
                throw new InvalidOperationException("Adding to an UNDEFINED subset loc ref");
        }
    }

    public Card SimpleRemove()
    {
        var list = GetCards();

        int idx = locIdentifier switch
        {
            CardLocTypes.TOP => list.Count - 1,
            CardLocTypes.BOTTOM => 0,
            CardLocTypes.NUMBER => locid,
            _ => throw new InvalidOperationException("Removing from an UNDEFINED subset loc ref"),
        };

        Card card = list[idx];
        list.RemoveAt(idx);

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
        var list = _root._list;
        int idx = -1;

        if (list is not null)
        {
            idx = list.IndexOf(c);
        }
        else
        {
            int n = 0;
            for (uint m = _mask; m != 0; m &= m - 1, n++)
            {
                if (_source[BitOperations.TrailingZeroCount(m)].Equals(c))
                {
                    idx = n;
                    break;
                }
            }
        }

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
