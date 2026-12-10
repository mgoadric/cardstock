using System.Diagnostics;
using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Actions
{
    public class CardForgetAction : GameAction
    {
        private readonly CardLocReference location;
        private readonly Stack<Card> notforgotten = new();

        public CardForgetAction(CardLocReference loc, Logger? script) : base("forget", script)
        {
            if (loc.type == CCType.MEMORY)
            {
                location = loc;
            }
            else
            {
#if DEBUGGING
                Debug.WriteLine(loc.name);
#endif
                throw new InvalidOperationException();
            }
        }
        public override Dictionary<string, object> Execute(bool inChoice = false)
        {
            notforgotten.Push(location.Remove());
            var data = new Dictionary<string, object>
            {
                ["action"] = prefix,
                ["location"] = location.cardList.ToJSON(),
            };
            return data;
        }
        public override void Undo()
        {
            location.Add(notforgotten.Pop());
        }

#if DEBUGGING
        public override string ToString()
        {
            return "CardForgetAction: To be removed: " + location.name;
        }
#endif
    }

}