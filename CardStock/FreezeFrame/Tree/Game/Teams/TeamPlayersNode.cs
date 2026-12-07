using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree.Collections;

namespace CardStock.FreezeFrame.Tree.Game.Teams;

public class TeamPlayersNode(OwnerNode<Team> owner) : CollectionNode
{
    public IEnumerable<object> GetCollection(GameContext context)
    {
        return owner.GetWho(context).teamPlayers;
    }
}