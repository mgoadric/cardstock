namespace CardStock.CardEngine
{
    public readonly struct PointMap : ICloneable, PointTable
    {

        private readonly Dictionary<string, Dictionary<string, int>> pointLookups;

        private readonly CachedKey[] compiled;

        // global cache
        public static readonly PointMap Empty = new([]);

        // cache score index lookup table
        private readonly int[] scores;

        private readonly struct CachedKey(string[] atts, Dictionary<string, int> scores)
        {
            public readonly string[] Atts = atts;
            public readonly Dictionary<string, int> Scores = scores;
            public readonly Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> SpanScores = scores.GetAlternateLookup<ReadOnlySpan<char>>();
        }

        public PointMap(List<ValueTuple<string, string, int>> input, CardGame? game = null)
        {
            pointLookups = [];

            foreach (var award in input)
            {
                if (pointLookups.TryGetValue(award.Item1, out Dictionary<string, int>? value))
                {
                    if (!value.TryAdd(award.Item2, award.Item3))
                    {
                        value[award.Item2] += award.Item3;
                    }
                }
                else
                {
                    pointLookups[award.Item1] = new Dictionary<string, int>{
                        {award.Item2, award.Item3}
                    };
                }
            }

            compiled = new CachedKey[pointLookups.Count];
            int i = 0;

            foreach (var kvp in pointLookups)
            {
                compiled[i++] = new CachedKey(kvp.Key.Split(','), kvp.Value);
            }

            // build hot cache
            scores = [];
            if (game is not null)
            {
                var all = new int[game.CardCount];
                int filled = 0;

                foreach (var deck in game.sourceDeck.Values)
                {
                    foreach (var card in deck)
                    {
                        all[card.uid] = ComputeScore(card);
                        filled++;
                    }
                }

                if (filled == all.Length)
                {
                    scores = all;
                }
            }
        }

        public int GetScore(Card c)
        {
            var scores = this.scores;
            int uid = c.uid;

            if (uid < scores.Length)
            {
                return scores[uid];
            }
            else
            {
                return ComputeScore(c);
            }
        }

        private int ComputeScore(Card c)
        {
            int total = 0;
            foreach (var lookup in compiled)
            {
                var atts = lookup.Atts;

                if (atts.Length == 1)
                {
                    if (lookup.Scores.TryGetValue(c.ReadAttribute(atts[0]), out int single))
                    {
                        total += single;
                    }
                    continue;
                }

                if (TryGetMulti(lookup, atts, c, out int multi))
                {
                    total += multi;
                }
            }
            return total;
        }

        private static bool TryGetMulti(CachedKey lookup, string[] atts, Card c, out int value)
        {
            int length = atts.Length - 1;

            foreach (string att in atts)
            {
                length += c.ReadAttribute(att).Length;
            }

            Span<char> buffer = new char[length];

            int pos = 0;

            for (int i = 0; i < atts.Length; i++)
            {
                if (i != 0)
                {
                    buffer[pos++] = ',';
                }

                string val = c.ReadAttribute(atts[i]);
                val.AsSpan().CopyTo(buffer[pos..]);
                pos += val.Length;
            }

            return lookup.SpanScores.TryGetValue(buffer, out value);
        }

        // This is a readonly struct, so no cloning necessary.
        // IS THIS TRUE FOR MCTS????
        // will be changin with update pointmap action
        public object Clone()
        {
            return this;
        }

        public Dictionary<string, Dictionary<string, int>> ToJSON()
        {
            return pointLookups;
        }

        public override bool Equals(object? obj)
        {

            if (obj is null)
            { return false; }

            if (obj is not PointMap p)
            { return false; }

            if (pointLookups.Count != p.pointLookups.Count)
            { return false; }

            foreach (string key in pointLookups.Keys)
            {
                if (!p.pointLookups.ContainsKey(key))
                {
                    return false;
                }
                var otherscores = p.pointLookups[key];
                if (otherscores.Count != p.pointLookups[key].Count)
                { return false; }

                foreach (string key2 in pointLookups[key].Keys)
                {
                    if (!otherscores.ContainsKey(key2))
                    {
                        return false;
                    }
                    if (otherscores[key2] != pointLookups[key][key2])
                    { return false; }
                }
            }

            return true;

        }

        public override int GetHashCode()
        {
            int hash = 0;
            foreach (string key in pointLookups.Keys)
            {
                hash ^= key.GetHashCode();
                foreach (string key2 in pointLookups[key].Keys)
                {
                    hash ^= key2.GetHashCode();
                    hash ^= pointLookups[key][key2].GetHashCode();
                }
            }
            return hash;
        }
        public static bool operator ==(PointMap left, PointMap right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(PointMap left, PointMap right)
        {
            return !(left == right);
        }
    }
}