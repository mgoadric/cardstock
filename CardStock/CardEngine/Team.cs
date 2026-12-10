namespace CardStock.CardEngine{
    /**********
     * Teams are Owners that have a list of Players who form a team in the game.
     */
    public class Team(string name, int id, CardSource cardSource) : Owner(name, id, cardSource)
    {
        public List<Player> teamPlayers = [];

        public bool IsMember(int playerIdx) {
            foreach (Player p in teamPlayers) {
                if (p.id == playerIdx) {
                    return true;
                }
            }
            return false;
        }

        public new Team Clone(CardSource newSource)
        {
            Team other = new(name, id, newSource);
            other.intBins = intBins.Clone(other);
            other.stringBins = stringBins.Clone(other);
            other.pointBins = pointBins.Clone(other);
            other.cardBins = new CardStorage(other);
            other.teamPlayers = [];
            return other;
        }
    }
}