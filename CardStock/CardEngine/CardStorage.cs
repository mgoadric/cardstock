using System.Runtime.InteropServices;
using System.Text;

namespace CardStock.CardEngine
{
    public class CardStorage(Owner owner)
    {
        public const char delimiter = '_';
        // turn double lookup, since it was string before
        private readonly Dictionary<(CCType Type, string Key), CardCollection> dict = [];
        // Lookup index by type: plain string keys use the fast non-randomized string comparer.
        private readonly Dictionary<string, CardCollection>?[] byType = new Dictionary<string, CardCollection>?[6];
        public Owner owner = owner;

        public CardCollection this[CCType type, string key]
        {
            get
            {
                var bin = byType[(int)type] ??= [];
                if (bin.TryGetValue(key, out CardCollection? coll))
                {
                    return coll;
                }

                coll = new CardCollection(type, owner.cardSource)
                {
                    owner = this,
                    name = key
                };
                // track it in the CardSource array
                coll.Track();

                dict[(type, key)] = coll;
                bin[key] = coll;

                return coll;
            }
            set
            {
                dict[(type, key)] = value;
                (byType[(int)type] ??= [])[key] = value;
            }
        }

        public IEnumerable<CardCollection> Values()
        {
            return dict.Values;
        }

        public List<CardCollection> Indexed(CCType type, string name)
        {
            List<CardCollection> ret = [];
            foreach (var kvp in dict) // this could be time-consuming. Better way to organize?
            {
                if (kvp.Key.Type == type && kvp.Key.Key.StartsWith(name, StringComparison.Ordinal))
                {
                    ret.Add(kvp.Value);
                }
            }
            return ret;
        }

        public override bool Equals(object? obj)
        {
            //System.Console.WriteLine("INTO CARDSTORAGE EQUALITY");
            if (obj is null)
            { return false; }

            if (obj is not CardStorage cs)
            { return false; }

            if (cs.owner.id != owner.id)
            { Console.WriteLine("Owner names not equal"); return false; }

            if (cs.owner.GetType() != owner.GetType())
            { Console.WriteLine("Owner types not equal"); return false; }

            if (!cs.dict.SequenceEqual(dict))
            { //Console.WriteLine("Dictionary of Card Collections not equal");
                return false;
            }

            return true;
        }


        public bool InfoSetEqual(CardStorage s2, int playeridx)
        {
            foreach (var k in dict.Keys)
            {
                CardCollection collection1 = dict[k];
                if (collection1.type == CCType.VISIBLE || collection1.type == CCType.MEMORY
                    || (collection1.type == CCType.INVISIBLE && owner.GetType() == typeof(Player)
                    && owner.id == playeridx) || (owner.GetType() == typeof(Team)
                    && ((Team)owner).IsMember(playeridx)))
                {
                    if (s2.dict.ContainsKey(k))
                    {
                        if (!collection1.Equals(s2.dict[k]))
                        { return false; }
                    }
                    else
                    { return false; }
                }
                else
                {
                    if (dict[k].Count != s2.dict[k].Count)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public int GetInfoSetHashCode(int playeridx)
        {
            int ret = 0;

            foreach (var k in dict.Keys)
            {
                CardCollection collection1 = dict[k];
                if (collection1.type == CCType.VISIBLE || collection1.type == CCType.MEMORY
                    || (collection1.type == CCType.INVISIBLE && owner.GetType() == typeof(Player)
                    && owner.id == playeridx) || (owner.GetType() == typeof(Team)
                    && ((Team)owner).IsMember(playeridx)))
                {
                    ret ^= dict[k].GetHashCode();
                }
                else
                {
                    ret ^= dict[k].Count;
                }
            }
            return ret;
        }


        public override int GetHashCode()
        {
            int hash = 0;
            foreach (var k in dict.Keys)
            {
                hash ^= dict[k].GetHashCode();
            }
            return hash;
        }
        public override string ToString()
        {
            StringBuilder ret = new();
            foreach (var s in dict.Keys)
            {
                ret.Append(dict[s].ToString());
            }
            return ret.ToString();
        }
    }
}
