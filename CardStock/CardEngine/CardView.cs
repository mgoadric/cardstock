using System.Collections;
using System.Numerics;

namespace CardStock.CardEngine
{
    public readonly struct CardView : IReadOnlyList<Card>
    {
        internal readonly CardSource _source;
        internal readonly List<int>? _ids;
        internal readonly int[]? _maskUids;
        internal readonly uint _mask;

        public CardView(CardSource source, List<int> ids)
        {
            _source = source;
            _ids = ids;
        }

        public CardView(CardSource source, int[] uids, uint mask)
        {
            _source = source;
            _maskUids = uids;
            _mask = mask;
        }

        public CardSource Source => _source;

        public List<int>? IdList => _ids;

        public int Count => _ids?.Count ?? BitOperations.PopCount(_mask);

        public int IdAt(int index)
        {
            if (_ids is not null)
            {
                return _ids[index];
            }

            uint m = _mask;
            for (int i = 0; i < index; i++)
            {
                m &= m - 1;
            }
            if (m == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return _maskUids![BitOperations.TrailingZeroCount(m)];
        }

        public Card this[int index] => _source[IdAt(index)];

        public void AddIdsTo(List<int> target)
        {
            if (_ids is not null)
            {
                target.AddRange(_ids);
                return;
            }

            for (uint m = _mask; m != 0; m &= m - 1)
            {
                target.Add(_maskUids![BitOperations.TrailingZeroCount(m)]);
            }
        }

        public List<int> CopyIds()
        {
            var ret = new List<int>(Count);
            AddIdsTo(ret);
            return ret;
        }

        public int[] IdsToArray()
        {
            var ret = new int[Count];
            int i = 0;
            foreach (int uid in Ids())
            {
                ret[i++] = uid;
            }
            return ret;
        }

        public void CopyTo(Array array, int index)
        {
            foreach (Card c in this)
            {
                array.SetValue(c, index++);
            }
        }

        public IdEnumerator Ids() => new(this);

        public CardEnumerator GetEnumerator() => new(this);

        public override string ToString()
        {
            return "[" + string.Join(", ", this) + "]";
        }

        IEnumerator<Card> IEnumerable<Card>.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
