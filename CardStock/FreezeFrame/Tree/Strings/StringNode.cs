namespace CardStock.FreezeFrame.Tree.Strings;

public interface StringNode : IGameNode
{
    string GetString(GameContext context);

    static StringLiteralNode Literal(string line)
    {
        return new StringLiteralNode(line);
    }
}