using CardStock.Players;

namespace CardStock.CardEngine
{
    /*******
     * Players are Owners of things that can also be on a team.
     * They have an AIPlayer that is called on to make a
     * decision when a "choice" is found in the game
     */
    public class Player(string name, int id, CardSource cardSource) : Owner(name, id, cardSource) {

        // Players can be part of Teams of Players, and can access
        // their shared storage
        public Team team;

        // The particular AI is supplied by the GameIterator later
        public AIPlayer? decision;

        // Not much happening here, everything taken care of in the 
        // Owner class, again decisions are handled later 
        // with the GameIterator for this CardGame

        public new Player Clone(CardSource newSource)
        {
            Player other = new(name, id, newSource);
            other.intBins = intBins.Clone(other);
            other.stringBins = stringBins.Clone(other);
            other.pointBins = pointBins.Clone(other);
            other.cardBins = new CardStorage(other);
            return other;
        }
    }
}
