using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Actions
{

    public class CreateCardsAction : GameAction
    {
        readonly CardCollection location;
        readonly List<int> before = [];
        readonly CardTree deck;
        readonly string name;
        public CreateCardsAction(CardCollection loc, CardTree d, string n, CardGame cg, Logger? script) : base("createcards", script)
        {
            location = loc;
            deck = d;
            name = n;
            this.cg = cg;
        }
        public override Dictionary<string, object> Execute(bool inChoice = false)
        {
            before.AddRange(location.Ids);
            var data = new Dictionary<string, object>
            {
                ["action"] = prefix,
                ["cards"] = cg.SetDeck(deck, location, name, script),
                ["location"] = location.ToJSON()
            };
            //script?.WriteToJSON(data);

            script?.AddStart(location.MovementName());
            return data;
        }
        public override void Undo()
        {
            location.SetIds(before);
        }
        public override string ToString()
        {
            return "CreateCardsAction: " + "Location: " + location.name + "; Cards: " + location.AllCards();
        }
    }
}