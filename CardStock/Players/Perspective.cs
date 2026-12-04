using CardStock.CardEngine;
using CardStock.Evaluation;
using CardStock.FreezeFrame;
using CardStock.FreezeFrame.Tree;
using System.Diagnostics;
namespace CardStock.Players
{
    public class Perspective(int idx, TreeIterator actualgameiterator)
    {
        private readonly int idx = idx;
        private readonly TreeIterator actualgameiterator = actualgameiterator;

        public Tuple<CardGame, TreeIterator> GetPrivateGame()
        {
            Debug.WriteLine("Original Game!!!");
            Debug.WriteLine(actualgameiterator.Game);

            CardGame privategame = actualgameiterator.Game.CloneSecret(idx);

            Debug.WriteLine("Cloned Game!!!");
            Debug.WriteLine(privategame);

            TreeIterator privategameiterator = actualgameiterator.Clone(privategame);
            return new Tuple<CardGame, TreeIterator>(privategame, privategameiterator);
        }

        public int NumberOfPlayers()
        {
            return actualgameiterator.Game.players.Length;
            }

        public int GetIdx()
        {
            return idx;
        }

        public bool TestingClone()
        {
            CardGame cg = actualgameiterator.Game.Clone();
            if (!cg.Equals(actualgameiterator.Game))
            {
                Console.WriteLine("Clone CardGame Not Equal -- Returning false");
                return false;
            }
            TreeIterator g2 = actualgameiterator.Clone(cg);
            if (!g2.Equals(actualgameiterator))
            { 
                Console.WriteLine("Clone IGameIterator Not Equal -- Returning false"); 
                return false; 
            }

            return true;
        }
        public bool TestingCloneSecret()
        {
            CardGame cg = actualgameiterator.Game.CloneSecret(0);
            

            if (!cg.Equals(actualgameiterator.Game))
            {
                Console.WriteLine("CloneSecret CardGame not equal -- Returning False"); 
                return false;
            }
            TreeIterator g2 = actualgameiterator.Clone(cg);

            if (!g2.Equals(actualgameiterator))
            {
                Console.WriteLine("CloneSecret IGameIterator not equal -- Returning False"); 
                return false;
            }

            return true;
        }
        public bool TestCloneSecretClone()
        {
            CardGame cg = actualgameiterator.Game.CloneSecret(0);
            CardGame clone = cg.Clone();
            CardGame clone2 = clone.Clone();
            if (clone.Equals(cg))
            { 
                Console.WriteLine("Clonesecret equals Cloned CloneSecret"); 
            }
            else 
            { 
                Console.WriteLine("Clonesecret Clone fail"); 
            }
            if (clone2.Equals(clone))
            {
                Console.WriteLine("CloneSecret's Clone Clone equals CloneSecret's Clone");
            }
            return true;
        }
       
    }
}
