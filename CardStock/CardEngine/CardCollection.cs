using System.Text;

namespace CardStock.CardEngine
{
    public enum CCType
    {
        VISIBLE, INVISIBLE, HIDDEN, OTHERS, VIRTUAL, MEMORY
    }

    public class CardCollection
    {
        public string name;
        public CCType type;
        public CardStorage owner;
        public readonly CardSource source;
        private readonly List<int> ids;
        private HashSet<int>? knownIds;
        private IEnumerable<object>? boxedView;

        public CardCollection(CCType type, CardSource source) : this(type, source, new List<int>(4))
        {
        }

        public CardCollection(CCType type, CardSource source, List<int> ids)
        {
            this.type = type;
            this.source = source;
            this.ids = ids;
        }

        public int Count => ids.Count;

        public List<int> Ids => ids;

        public CardView AllCards() => new(source, ids);

        public IEnumerable<object> BoxedCards() => boxedView ??= new CardView(source, ids);

        public void Add(Card c)
        {
            ids.Add(c.uid);
        }

        public void AddKnown(Card c)
        {
            knownIds ??= new(4);
            knownIds.Add(c.uid);

            if (knownIds.Count > ids.Count)
            {
                Console.WriteLine(knownIds.Count + ">" + ids.Count);
                Console.WriteLine("Known records ... ");

                foreach (int kc in knownIds)
                {
                    Console.WriteLine(source[kc]);
                }

                Console.WriteLine("Actual cards.. ");
                foreach (Card cc in AllCards())
                {
                    Console.WriteLine(cc);
                }

                throw new Exception();
            }
        }

        public void ClearKnown()
        {
            if (knownIds is not null && knownIds.Count != 0)
            {
                knownIds.Clear();
            }
        }

        public void RemoveKnown(Card c)
        {
            knownIds?.Remove(c.uid);
        }

        public IEnumerable<int> KnownIds()
        {
            return knownIds ?? Enumerable.Empty<int>();
        }

        public int KnownCount()
        {
            return knownIds?.Count ?? 0;
        }

        public int IndexOf(Card c)
        {
            return ids.IndexOf(c.uid);
        }

        public void Add(Card c, int idx)
        {
            ids.Insert(idx, c.uid);
        }

        public void AddBottom(Card c)
        {
            ids.Insert(0, c.uid);
        }

        public void Clear()
        {
            ids.Clear();
        }

        public Card Get(int idx)
        {
            return source[ids[idx]];
        }

        public Card Peek()
        {
            if (ids.Count > 0)
            {
                return source[ids[^1]];
            }
            throw new InvalidOperationException();
        }

        public Card Remove()
        {
            int last = ids.Count - 1;
            int uid = ids[last];
            ids.RemoveAt(last);
            return source[uid];
        }

        public void Remove(Card c)
        {
            ids.Remove(c.uid);
        }

        public Card RemoveAt(int idx)
        {
            int uid = ids[idx];
            ids.RemoveAt(idx);
            return source[uid];
        }

        public void SetIds(List<int> newIds)
        {
            ids.Clear();
            ids.AddRange(newIds);
        }

        public void SetName(string name)
        { this.name = name; }

        public CardCollection ShallowCopy()
        {
            return new CardCollection(type, source, ids)
            {
                name = name,
                owner = owner,
            };
        }

        public void Shuffle(Random random)
        {
            int n = ids.Count;

            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                (ids[n], ids[k]) = (ids[k], ids[n]);
            }
        }

        public void Sort(PointMap pointMap)
        {
            ids.Sort((a, b) =>
            {
                int sa = pointMap.GetScore(source[a]);
                int sb = pointMap.GetScore(source[b]);
                if (sa == sb) return 0;
                else if (sa > sb) return -1;
                else return 1;
            });
        }

        public string TranscriptName()
        {
            return owner.owner.name + ":" + type + ":" + name;
        }

        public Dictionary<string, object> ToJSON()
        {
            string[] split = name.Split("_");
            var data = new Dictionary<string, object>
            {
                ["owner"] = owner.owner.name,
                ["type"] = type.ToString(),
                ["name"] = split[0],
                ["index"] = int.Parse(split[1])
            };
            return data;
        }

        public string MovementName()
        {
            return owner.owner.name + "_" + type + "_" + name;
        }

        public CardCollection EmptyClone()
        {
            return new CardCollection(type, source)
            {
                name = name,
                owner = owner
            };
        }

        public CardCollection DeepCopy()
        {
            return new CardCollection(type, source, new List<int>(ids))
            {
                name = name,
                owner = owner
            };
        }

        public override string ToString()
        {
            StringBuilder ret = new();
            ret.Append("CardCollection " + name + " (CC TYPE: " + type.ToString() + ")\r\n");
            if (ids.Count == 0) { ret.Append("|CardCollection is empty|\r\n"); }
            foreach (Card card in AllCards())
            {
                ret.Append(card.ToString() + "\r\n");
            }
            return ret.ToString();
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            { return false; }

            if (obj is not CardCollection othercardcollection)
            { return false; }

            if (type != othercardcollection.type)
            { return false; }

            if (owner.owner.id != othercardcollection.owner.owner.id)
            { return false; }

            if (owner.owner.GetType() != othercardcollection.owner.owner.GetType())
            { return false; }

            if (!ids.SequenceEqual(othercardcollection.ids))
            { return false; }

            return true;
        }

        public override int GetHashCode()
        {
            int hash = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                hash ^= source[ids[i]].GetHashCode();
            }
            return hash;
        }

        public bool Contains(Card c)
        {
            return ids.Contains(c.uid);
        }
    }
}
