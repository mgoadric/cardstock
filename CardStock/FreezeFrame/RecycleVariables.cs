using CardStock.CardEngine;
using System.Diagnostics;

namespace CardStock.FreezeFrame
{
    public class RecycleVariables
    {
        private readonly Dictionary<string, object> vars;

        public RecycleVariables() : this([])
        {

        }

        public RecycleVariables(Dictionary<string, object> vars)
        {
            this.vars = vars;
        }

        public RecycleVariables Clone(CardGame cg)
        {
            var ret = new RecycleVariables(CloneDictionary(cg));

            return ret;
        }

        public object Get(string text)
        {
            return vars[text];
        }

        public void Put(string k, object v)
        {
            vars[k] = v;
        }
        public void Remove(string k)
        {
            vars.Remove(k);
        }

        public Dictionary<string, object> CloneDictionary(CardGame newgame)
        {
            var ret = new Dictionary<string, object>(vars);

            foreach (var (key, o) in vars)
            {
                switch (o)
                {
                    case int or bool or string:
                        break;

                    case string[] sa:
                        ret[key] = sa.Clone();
                        break;

                    case Player p:
                        ret[key] = newgame.players[p.id];
                        break;

                    case List<Player> lp:
                        {
                            var newlist = new List<Player>(lp.Count);
                            foreach (Player player in lp)
                            {
                                newlist.Add(newgame.players[player.id]);
                            }
                            ret[key] = newlist;
                            break;
                        }

                    case Team t:
                        ret[key] = newgame.teams[t.id];
                        break;

                    case List<Team> lt: // NEED TO TEST
                        {
                            var newlist = new List<Team>(lt.Count);
                            foreach (Team team in lt)
                            {
                                newlist.Add(newgame.teams[team.id]);
                            }
                            ret[key] = newlist;
                            break;
                        }

                    case Card c:
                        ret[key] = newgame.sourceDeck[c.back][c.id];
                        break;

                    case List<Card> clist:
                        ret[key] = CloneCards(clist, newgame);
                        break;

                    case List<object> olist:
                        {
                            var element = olist.FirstOrDefault();
                            Debug.WriteLine("what is this???" + key + ":" + element?.GetType());
                            if (element is int)
                            {
                                ret[key] = new List<object>(olist); // boxed ints are immutable
                            }
                            else if (element is Card)
                            {
                                var newlist = new List<Card>(olist.Count);
                                foreach (object cd in olist)
                                {
                                    var card = (Card)cd;
                                    newlist.Add(newgame.sourceDeck[card.back][card.id]);
                                }
                                ret[key] = newlist;
                            }
                            else
                            {
                                throw new Exception();
                            }
                            break;
                        }

                    case CardLocReference clr:
                        if (clr.cardList.type == CCType.VIRTUAL)
                        {
                            CardCollection ccclone = clr.cardList.EmptyClone();
                            foreach (Card oldc in clr.AllCards())
                            {
                                ccclone.Add(newgame.sourceDeck[oldc.back][oldc.id]);
                            }
                            ret[key] = ccclone;
                        }
                        else
                        {
                            // Look up in the new cardgame by name???
                            throw new NotImplementedException();
                        }
                        break;

                    case CardCollection cc: // NEED TO TEST XX
                        if (cc.type == CCType.VIRTUAL)
                        {
                            CardCollection ccclone = cc.EmptyClone();
                            foreach (Card oldc in cc.AllCards())
                            {
                                ccclone.Add(newgame.sourceDeck[oldc.back][oldc.id]);
                            }
                            ret[key] = ccclone;
                        }
                        else
                        {
                            Owner owner = cc.owner.owner;
                            Owner newowner;
                            if (owner is Player)
                            { newowner = newgame.players[owner.id]; }
                            else if (owner is Team)
                            { newowner = newgame.teams[owner.id]; }
                            else if (owner.id == 0)
                            { newowner = newgame.table[0]; }
                            else
                            { throw new Exception(); } // NOT IMPLEMENTED OTHER TYPES OF OWNER

                            ret[key] = newowner.cardBins[cc.type, cc.name];
                        }
                        break;

                    // TODO WHAT ABOUT List<Object>????
                    // it is really a List<CardLocReference>

                    default:
                        Console.WriteLine("Error: key: " + key + ", object " + o + " is  type " + o.GetType());
                        throw new Exception();
                }
            }

            return ret;
        }

        private static List<Card> CloneCards(List<Card> cards, CardGame newgame)
        {
            var l = new List<Card>(cards.Count);
            foreach (Card card in cards)
            {
                l.Add(newgame.sourceDeck[card.back][card.id]);
            }
            return l;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            { return false; }

            if (obj is not RecycleVariables other)
            { return false; }

            foreach (string key in vars.Keys)
            {
                var thistemp = vars[key];
                var othertemp = other.vars[key];
                if (thistemp is int i && othertemp is int j)
                { if (i != j) { Console.WriteLine("Ints not equal in vars"); return false; } }
                else if (thistemp is bool b && othertemp is bool bc)
                { if (b != bc) { Console.WriteLine("Bool not equal in vars"); return false; } }
                else if (thistemp is string s && othertemp is string st)
                { if (!s.Equals(st)) { Console.WriteLine("String not equal in vars"); return false; } }
                else if (thistemp is string[] sa && othertemp is string[] osa)
                { if (!sa.SequenceEqual(osa)) { Console.WriteLine("String Arrays not equal in vars"); return false; } }
                else if (thistemp is Player p && othertemp is Player op)
                { if (!p.Equals(op)) { Console.WriteLine("Player not equal in vars"); return false; } }
                else if (thistemp is List<Player> lp && othertemp is List<Player> olp)
                { if (!lp.SequenceEqual(olp)) { Console.WriteLine("List Player not equal in vars"); return false; } }
                else if (thistemp is List<Team> lt && othertemp is List<Team> olt)
                { if (!lt.SequenceEqual(olt)) { Console.WriteLine("List Team not equal in vars"); return false; } }
                else if (thistemp is Team t && othertemp is Team ot)
                { if (!t.Equals(ot)) { Console.WriteLine("Team not equal in vars"); return false; } }
                else if (thistemp is Card c && othertemp is Card oc)
                { if (!c.Equals(oc)) { Console.WriteLine("Card not equal in vars"); return false; } }
                else if (thistemp is List<Card> lc && othertemp is List<Card> olc)
                { if (!lc.SequenceEqual(olc)) { Console.WriteLine("List Card not equal in vars"); return false; } }
                else if (thistemp is CardCollection cc && othertemp is CardCollection occ)
                { if (!cc.Equals(occ)) { Console.WriteLine("CardCollection not equal in vars"); return false; } }
                else { throw new NotImplementedException(); }
            }


            // if (!other.vars.SequenceEqual(vars))
            //{  // UNFORTUNATELY NEED TO HARDCODE HOW TO DEAL WITH CERTAIN THINGS
            //return false; }

            return true;
        }

        public override int GetHashCode() { return 0; }
    }
}

/**Console.WriteLine("Vars don't equal:");
                Console.WriteLine("First mapping:");
                foreach (string key in vars.Keys)
                {
                    
                    if (vars[key].Equals(other.vars[key]))
                    { Console.WriteLine("this one is okay"); }
                    Console.WriteLine(key + " --> " + vars[key].ToString());
                    if (vars[key] is String[] s)
                    {
                        for (int i = 0; i<s.Length; i++)
                        {
                            if (!s[i].Equals((other.vars[key] as String[])[i]))
                                    { Console.WriteLine(s[i].ToString()); }
                        }
                    }
                }
                Console.WriteLine("Second mapping:");
                foreach (string key in other.vars.Keys)
                {
                    Console.WriteLine(key + " --> " + vars[key].ToString());
                }
    */