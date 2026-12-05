namespace CardStock.FreezeFrame.Tree.Strings;

public class StringLiteralNode(string value) : StringNode
{
    private readonly string _value = value;

    public string GetString(GameContext context)
    {
        return _value;
    }
}