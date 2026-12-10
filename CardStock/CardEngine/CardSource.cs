namespace CardStock.CardEngine
{
    public sealed class CardSource
    {
        private Card[] _cards = [];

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

        public void CopyOf(CardSource other)
        {
            _cards = other._cards;
            Count = other.Count;
        }
    }
}
