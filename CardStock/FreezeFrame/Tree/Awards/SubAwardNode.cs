using System.Runtime.CompilerServices;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree.Awards;

public class SubAwardNode : IGameNode
{
    private readonly StringNode _key, _value;

    public SubAwardNode(StringNode key, StringNode value)
    {
        this._key = key;
        this._value = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetKey(GameContext context)
    {
        return _key.GetString(context);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetValue(GameContext context)
    {
        return _value.GetString(context);
    }
}