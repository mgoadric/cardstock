using System.Diagnostics;
using CardStock.CardEngine;
using CardStock.Evaluation;

namespace CardStock.FreezeFrame.Actions
{
    public class CardSwapAllAction : GameAction
    {
        public CardLocReference startLocation;
        public CardLocReference endLocation;

        public CardSwapAllAction(CardLocReference start, CardLocReference end, Logger? script) : base("swapall", script)
        {
            if (start.cardList.type == CCType.MEMORY)
            {
#if DEBUGGING
                Console.WriteLine("start is a mem loc " + start.name + ", " + end.name);
#endif
                throw new NotSupportedException();
            }
            if (start.cardList.type == CCType.VIRTUAL)
            {
#if DEBUGGING
                Debug.WriteLine("start is a virtual loc " + start.name + ", " + end.name);
#endif
                throw new NotSupportedException();
            }
            if (end.cardList.type == CCType.VIRTUAL)
            {
#if DEBUGGING
                Debug.WriteLine("end is a virtual loc " + start.name + ", " + end.name);
#endif
                throw new NotSupportedException();
            }
            if (end.cardList.type == CCType.MEMORY)
            {
                Console.WriteLine("end is a mem loc");
                throw new NotSupportedException();
            }
            startLocation = start;
            endLocation = end;
        }

        public override Dictionary<string, object> Execute(bool inChoice = false)
        {
            try
            {
                if (startLocation.Count() != 0 && endLocation.Count() != 0)
                {

                    var data = new Dictionary<string, object>();
                    if (script is not null)
                    {
                        data["action"] = prefix;
                        data["first"] = startLocation.cardList.ToJSON();
                        data["second"] = endLocation.cardList.ToJSON();
                    }

                    Queue<Card> temp = new();
                    foreach (var card in startLocation.cardList.AllCards())
                    {
                        temp.Enqueue(card);
                    }
                    startLocation.cardList.Clear();
                    foreach (var card in endLocation.cardList.AllCards())
                    {
                        startLocation.cardList.Add(card);
                        card.Owner = startLocation.cardList;
                        if (!inChoice)
                        {
                            script?.AddToMovementFile(endLocation.cardList, startLocation.cardList);
                        }
                    }
                    endLocation.cardList.Clear();
                    foreach (var card in temp)
                    {
                        endLocation.cardList.Add(card);
                        card.Owner = endLocation.cardList;
                        if (!inChoice)
                        {
                            script?.AddToMovementFile(startLocation.cardList, endLocation.cardList);
                        }
                    }

                    Debug.WriteLine("loc Counts " + startLocation.Count() + ", " + endLocation.Count());

                    if (!inChoice)
                    {
                        script?.AddToMovementFile(startLocation.cardList, endLocation.cardList);
                        script?.AddToMovementFile(endLocation.cardList, startLocation.cardList);

                        // Track here to see if it moved from a visible to invisible location TODO
                        // Then record the invisible as the last known location.
                        if (GameSimulator.exp!.imperfectLevel >= ImperfectLevel.TAKEN)
                        {

                            if (startLocation.cardList.type == CCType.INVISIBLE || startLocation.cardList.type == CCType.HIDDEN)
                            {
                                startLocation.cardList.ClearKnown();
                            }
                            if (endLocation.cardList.type == CCType.INVISIBLE || endLocation.cardList.type == CCType.HIDDEN)
                            {
                                endLocation.cardList.ClearKnown();
                            }

                            if (startLocation.cardList.type == CCType.VISIBLE && (endLocation.cardList.type == CCType.INVISIBLE || endLocation.cardList.type == CCType.HIDDEN))
                            {
                                //Console.WriteLine("Hiding a card that is known!!! " + startLocation.cardList.name + " -> " + endLocation.cardList.name);
                                foreach (var card in endLocation.cardList.AllCards())
                                {
                                    endLocation.cardList.AddKnown(card);
                                }
                            }
                            if (endLocation.cardList.type == CCType.VISIBLE && (startLocation.cardList.type == CCType.INVISIBLE || startLocation.cardList.type == CCType.HIDDEN))
                            {
                                //Console.WriteLine("Hiding a card that is known!!! " + startLocation.cardList.name + " -> " + endLocation.cardList.name);
                                foreach (var card in startLocation.cardList.AllCards())
                                {
                                    startLocation.cardList.AddKnown(card);
                                }
                            }
                        }
                    }
                    Debug.WriteLine("Swapped Cards from'" + startLocation + " to " + endLocation);

                    // Track here to see if it moved from a visible to invisible location TODO
                    // Then record the invisible as the last known location.
                    complete = true;
                    return data;
                }
                else
                {
                    Console.WriteLine("error: attempting to swap from empty location " + startLocation.ToString()); //TODO debug here
                    Console.WriteLine("swapping to " + endLocation.ToString());
                    throw new Exception();
                }
            }
            catch
            {
#if DEBUGGING
                Debug.WriteLine(startLocation.name);
#endif
                foreach (var card in startLocation.cardList.AllCards())
                {
                    Debug.WriteLine(card);
                }
                throw;
            }
        }

        public override void Undo()
        {
            if (complete)
            {
                Queue<Card> temp = new();
                foreach (var card in startLocation.cardList.AllCards())
                {
                    temp.Enqueue(card);
                }
                startLocation.cardList.Clear();
                foreach (var card in endLocation.cardList.AllCards())
                {
                    startLocation.cardList.Add(card);
                    card.Owner = startLocation.cardList;
                }
                endLocation.cardList.Clear();
                foreach (var card in temp)
                {
                    endLocation.cardList.Add(card);
                    card.Owner = endLocation.cardList;
                }
            }
            else
            {
                Debug.WriteLine("swap has not been executed yet");
                throw new NotSupportedException();
            }
        }
#if DEBUGGING
        public override string ToString()
        {
            return "CardSwapAllAction: StartLocation: " + startLocation.name + "; EndLocation: " + endLocation.name;
        }
#endif
    }
}