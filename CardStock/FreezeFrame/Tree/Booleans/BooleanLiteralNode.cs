namespace CardStock.FreezeFrame.Tree.Booleans;

public class BooleanLiteralNode(bool _value) : BooleanNode
{
    public bool GetBoolean(GameContext context)
    {
        return _value;
    }
}