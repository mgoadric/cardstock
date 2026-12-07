using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game;

public class OwnerVarNode(string key) : OwnerNode<Owner>
{
    private readonly string _key = key;

    public Owner GetWho(GameContext context)
    {
        var temp = context.GetVariable(_key);

        return temp switch
        {
            Player p => p,
            Team t => t,
            _ => throw new InvalidOperationException("P is not owner in ownervarnode!")
        };
    }
}