using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class PlayerListNode : OwnerListNode<Owner>
{
    public IEnumerable<Owner> GetOwners(GameContext context)
    {
        List<Owner> lst = [];
        int me = context.Game().currentPlayer.Peek().idx;

        for (int i = 0; i < context.Game().players.Length; i++)
        {
            if (i != me)
            {
                lst.Add(context.Game().players[i]);
            }
        }

        return lst;
    }
}