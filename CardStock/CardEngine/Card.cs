using System.Collections;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace CardStock.CardEngine
{
    public class Card(Dictionary<string, string> atts, int id, string back, int uid)
    {

        private readonly Dictionary<string, string> cardAtts = atts;
        public CardCollection Owner { get; set; }
        public readonly int id = id;
        // unique identifier, dont use for anything.
        public readonly int uid = uid;
        public int idX = id;
        // a card should have a back, separate from the last known place, per player.
        public string back = back;

        public Card Clone()
        {
            return new Card(cardAtts, id, back, uid);
        }

        public override string ToString()
        {
            // https://stackoverflow.com/questions/3871760/convert-dictionarystring-string-to-semicolon-separated-string-in-c-sharp
            return id + "!" + string.Join(";", cardAtts.Select(x => x.Key + "=" + x.Value)) + ":" + back;
            //return idX + ":" + back;
        }

        public Dictionary<string, object> ToJSON()
        {
            var data = new Dictionary<string, object>
            {
                ["id"] = id,
                ["attributes"] = cardAtts,
                ["back"] = back
            };
            return data;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Card c)
            {
                if ((c.id != this.id) || (c.back != this.back))
                { return false; }

                return true;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public string ReadAttribute(string attributeName)
        {
            if (!cardAtts.TryGetValue(attributeName, out string? value))
            {
                return "";
            }
            return value;
        }
    }

    public class CardComparer(PointTable scoring) : IComparer
    {
        private readonly PointTable scoring = scoring;

        public int Compare(object? x, object? y)
        {

            if (x is Card cx)
            {
                if (y is Card cy)
                {
                    return scoring.GetScore(cx) - scoring.GetScore(cy);
                }
            }
            return -1;
        }
    }
}
