namespace CardStock.CardEngine
{
    public sealed class CardSource
    {
        private Card[] _cards = [];

        // look up table of owners
        private CardCollection?[] _location = [];

        public int Count { get; private set; }

        public Card this[int uid] => _cards[uid];

        public void Register(Card c)
        {
            if (c.uid >= _cards.Length)
            {
                // ensure size for new cards to go
                Array.Resize(ref _cards, Math.Max(c.uid + 1, Math.Max(16, _cards.Length * 2)));
            }

            _cards[c.uid] = c;
            if (c.uid >= Count)
            {
                Count = c.uid + 1;
            }
        }

        public CardCollection LocationOf(Card c) => LocationOf(c.uid);

        public CardCollection LocationOf(int uid)
        {
            if (uid < _location.Length && _location[uid] is CardCollection cc)
            {
                return cc;
            }

            throw new InvalidOperationException("Card " + uid + " is not in any physical location");
        }

        internal void SetLocation(int uid, CardCollection cc)
        {
            if (uid >= _location.Length)
            {
                Array.Resize(ref _location, Math.Max(uid + 1, Math.Max(16, _location.Length * 2)));
            }

            _location[uid] = cc;
        }

        // remove old loc
        internal void ClearLocation(int uid, CardCollection cc)
        {
            if (uid < _location.Length && ReferenceEquals(_location[uid], cc))
            {
                _location[uid] = null;
            }
        }

        public void CopyOf(CardSource other)
        {
            _cards = other._cards;
            Count = other.Count;
            // locations are rebuilt as the clone's collections are filled
            _location = new CardCollection?[other._location.Length];
        }
    }
}
