using CardStock.CardEngine;
using CardStock.FreezeFrame.Tree;

namespace CardStock.FreezeFrame.Actions;

public class PlayerCreateAction(GameContext game, int count, Logger? script) : GameAction("createplayers", script)
{
    private readonly GameContext _game = game;
    public override Dictionary<string, object> Execute(bool inChoice = false)
    {
        var data = new Dictionary<string, object>
        {
            ["action"] = "players",
            ["count"] = count,
        };

        script?.WriteToJSON(data);
        _game.Game().AddPlayers(count, _game.GetIterator());

        data = new Dictionary<string, object>
        {
            ["action"] = "cycle",
            ["type"] = "now",
            ["who"] = _game.Game().CurrentPlayer().CurrentName()
        };

        script?.WriteToJSON(data);

        return [];
    }

    public override void Undo()
    {
        throw new NotImplementedException("This is not an action that will ever be undone!");
    }
}