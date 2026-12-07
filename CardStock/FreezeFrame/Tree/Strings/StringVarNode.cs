namespace CardStock.FreezeFrame.Tree.Strings;

public class StringVarNode(string key) : StringNode
{
    private readonly string _key = key;

    public string GetString(GameContext context)
    {
        var temp = context.GetVariable(_key);

        return temp switch
        {
            string s => s,
            _ => throw new InvalidOperationException("Variable is not of type s! key: " + _key),
        };
    }
}