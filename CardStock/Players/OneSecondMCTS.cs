using CardStock.CardEngine;
using CardStock.Evaluation;
using CardStock.FreezeFrame;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CardStock.Players
{
    //https://jeffbradberry.com/posts/2015/09/intro-to-monte-carlo-tree-search/
    public class OneSecondMCTS(Perspective perspective, DataCollector dc) : AIPlayer(perspective, dc)
    {
        public Dictionary<Tuple<CardGame, int>, int> plays = [];
        public Dictionary<Tuple<CardGame, int>, double> wins = [];
        public Dictionary<Tuple<CardGame, int>, Tuple<CardGame, int>[]> movestatetree = [];
        private CardGame privategame;
        private TreeIterator privateiterator;

        public override void Explore(List<string> allData)
        {
            // GAME SIMULATIONS TEST
            (privategame, privateiterator) = perspective.GetPrivateGame();

            int count = 0;
            Stopwatch sw = new();
            sw.Start();

            while (sw.Elapsed.TotalSeconds < 10)
            {
                RunSimulation();
                count++;
            }
            sw.Stop();
            Console.WriteLine("Player " + perspective.GetIdx() + " Rollouts: " + count);
            // for (int i = 0; i < NUMTESTS * numChoices; i++)
            // {               RunSimulation(); }
            //Console.WriteLine("Game after: " + cardGamesx[0]);

            //int j = 0;
            //foreach(var k in plays.Keys)
            //{
            //Console.WriteLine(j + " --> " + plays[k] + " --> " + wins[k]);
            //     j++;
            // }

        }

        public override int ChooseOption()
        {
            int myidx = perspective.GetIdx();
            double[] moverankingarray = new double[numChoices];
            Tuple<CardGame, int>[] movestates = movestatetree[new Tuple<CardGame, int>(privategame, myidx)];
            for (int x = 0; x < numChoices; x++)
            {

                if (movestates[x] != null)
                {
                    Tuple<CardGame, int> stateandplayer = movestates[x];
                    moverankingarray[x] = wins[stateandplayer] / plays[stateandplayer];
                }
            }
            var (min, max) = MinMaxIdx(moverankingarray);

            // TODO THIS IS MISSING LEAD HISTORY RECORDING!!
            // Record info for heuristic evaluation
            //RecordHeuristics(rankSum);

            return max;
        }

        public void RunSimulation()
        {
            // Each turn, need to check to see if we have enough information to make move using UCB
            // If we do (movelist.count() == choicenum), and we check the stats of each move
            // A predictable player is set for the currentplayers idx which wil chose the move determined by 
            // Movelist should be tuple array with each entry a state and a who played it
            // Its key should be a state and the idx of the player in charge

            HashSet<Tuple<CardGame, int>> visitedstates = [];
            CardGame cg = privategame.Clone();
            TreeIterator gameIterator = privateiterator.Clone(cg);
            for (int j = 0; j < numPlayers; j++)
            {
                cg.players[j].decision = null;
            }


            bool expand = true;

            // "Playing a simulated game"
            while (!gameIterator.AdvanceToChoice())
            {
                (List<GameActionCollection> allOptions, _) = gameIterator.BuildOptions();
                int idx = cg.currentPlayer.Peek().idx;
                Tuple<CardGame, int>[]? movelist = null;
                int c = 0;
                if (expand)
                {
                    int choicenum = allOptions.Count;
                    Tuple<CardGame, int> deliberator = Tuple.Create<CardGame, int>(cg.Clone(), idx);

                    if (!movestatetree.Keys.Contains(deliberator))
                    {
                        movestatetree[deliberator] = new Tuple<CardGame, int>[choicenum];
                    }
                    movelist = movestatetree[deliberator];

                    //Console.WriteLine("Choice num: " + choicenum + " Movelist Count: " + movelist.Count(s => s != null));
                    if (movelist.Count(s => s != null) == choicenum)
                    {
                        // USE UCB
                        double bestscore = 0;
                        c = 0;
                        double totalplays = 0;
                        foreach (Tuple<CardGame, int> stateandplay in (movelist))
                        {
                            totalplays += plays[stateandplay];
                        }
                        totalplays = Math.Log(totalplays);
                        for (int i = 0; i < movelist.Length; i++)
                        {
                            Tuple<CardGame, int> stateandplay = movelist[i];
                            double temp = wins[stateandplay] / plays[stateandplay];
                            temp += Math.Sqrt(2 * totalplays / plays[stateandplay]);
                            if (temp > bestscore)
                            {
                                bestscore = temp;
                                c = i;
                            }
                        }

                        allOptions[c].ExecuteAll();
                        gameIterator.PopCurrentNode();
                    }
                    else
                    {
                        c = gameIterator.ProcessChoice();
                    }
                }
                else { c = gameIterator.ProcessChoice(); }

                CardGame savestate = gameIterator.Game.Clone();

                // Stateandplayer is Tuple with state after move, and the idx of the player who made the move
                Tuple<CardGame, int> stateandplayer = Tuple.Create<CardGame, int>(savestate, idx);

                // IF THIS IS THE FIRST SIMULATION WHICH HAS ARRIVED AT THIS STATE::
                if (expand && (!plays.Keys.Contains(stateandplayer)))
                {
                    expand = false;
                    plays[stateandplayer] = 0;
                    wins[stateandplayer] = 0;
                    movelist?[c] = stateandplayer;
                }
                visitedstates.Add(stateandplayer);
            }

            // ProcessScore returns a sorted list 
            // where the winner is rank 0 for either min/max games.
            var results = gameIterator.ProcessScore();
            var mult = gameIterator.ProcessDirection();

            double[] inverseRankSum = new double[numPlayers];

            for (int j = 0; j < results.Length; j++)
            {
                inverseRankSum[j] = results[j] * mult;
            }
            // GO THROUGH VISITED STATES
            foreach (Tuple<CardGame, int> stateandplayer in visitedstates)
            {
                if (plays.Keys.Contains(stateandplayer))
                {
                    plays[stateandplayer] += 1;
                    wins[stateandplayer] += inverseRankSum[stateandplayer.Item2];
                }
            }
        }
    }
}