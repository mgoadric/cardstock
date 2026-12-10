using System.Collections;
using System.Numerics;

namespace CardStock.CardEngine;

public struct CardEnumerator(CardView view) : IEnumerator<Card>
{
    private IdEnumerator _ids = new(view);

    public readonly Card Current => view._source[_ids.Current];

    readonly object IEnumerator.Current => Current;

    public bool MoveNext() => _ids.MoveNext();
    public void Reset() => _ids = new(view);
    public readonly void Dispose() { }
}

public struct IdEnumerator : IEnumerator<int>
{
    private readonly List<int>? _ids;
    private readonly int[]? _maskUids;
    private readonly uint _mask;
    private uint _remaining;
    private int _i;

    public IdEnumerator(CardView view)
    {
        _ids = view._ids;
        _maskUids = view._maskUids;
        _mask = view._mask;
        _remaining = _mask;
        _i = -1;
        Current = 0;
    }

    public int Current { get; private set; }

    readonly object IEnumerator.Current => Current;

    public readonly IdEnumerator GetEnumerator() => this;

    public bool MoveNext()
    {
        if (_ids is not null)
        {
            if (++_i < _ids.Count)
            {
                Current = _ids[_i];
                return true;
            }
            return false;
        }

        if (_remaining == 0)
        {
            return false;
        }

        Current = _maskUids![BitOperations.TrailingZeroCount(_remaining)];
        _remaining &= _remaining - 1;
        return true;
    }

    public void Reset()
    {
        _i = -1;
        _remaining = _mask;
        Current = 0;
    }

    public readonly void Dispose() { }
}
