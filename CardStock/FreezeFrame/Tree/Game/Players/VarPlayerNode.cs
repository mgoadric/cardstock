using CardStock.CardEngine;

namespace CardStock.FreezeFrame.Tree.Game.Players;

public class VarPlayerNode(string key) : PlayerNode
{
    private readonly string _key = key;
    public Player GetWho(GameContext context)
    {
        var temp = context.GetVariable(_key);

        return temp switch
        {
            Player p => p,
            _ => throw new InvalidOperationException(_key + " is not a player!")
        };
    }
}