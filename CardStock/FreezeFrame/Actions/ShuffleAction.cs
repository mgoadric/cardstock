using System.Text.Json;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Actions
{
    public class ShuffleAction(CardLocReference location, Logger? script, Random random) : GameAction("shuffle", script)
    {
        private readonly CardLocReference location = location;
        private readonly List<int> unshuffled = [];
        private readonly Random random = random;

        public override Dictionary<string, object> Execute(bool inChoice = false)
        {
            location.AllCards().AddIdsTo(unshuffled);
            location.cardList.Shuffle(random);

            var data = new Dictionary<string, object>
            {
                ["action"] = prefix,
                ["location"] = location.cardList.ToJSON(),
            };
            //script?.WriteToJSON(data);
            return data;
        }
        public override void Undo()
        {
            location.cardList.SetIds(unshuffled);
            unshuffled.Clear();
        }

#if DEBUGGING
        public override string ToString()
        {
            return "ShuffleAction. Location: " + location.name;
        }
#endif
    }
}