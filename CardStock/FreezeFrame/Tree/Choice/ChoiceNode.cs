using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Choice;

public interface ChoiceNode : IGameNode
{
    void Expand(GameContext context, ChoiceState state);

    void RunCondact(GameContext context)
    {
        foreach (var collection in RunMultiaction(context))
        {
            var data = collection.ExecuteAll();
            context.Script()?.WriteToJSON(data);
        }
    }

    List<GameActionCollection> RunMultiaction(GameContext context);
}
