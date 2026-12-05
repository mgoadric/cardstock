namespace CardStock.FreezeFrame.Tree.Numbers;

public interface IntNode : IGameNode
{
    public static readonly IntLiteralNode ZERO = new(0);

    public abstract int GetInt(GameContext context);

    public static IntLiteralNode Literal(int value)
    {
        return new(value);
    }
}