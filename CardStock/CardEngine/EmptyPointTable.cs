namespace CardStock.CardEngine;

public class EmptyPointTable : PointTable
{
    public static readonly EmptyPointTable EMPTY = new();

    public int GetScore(Card c)
    {
        return 0;
    }

    public Dictionary<string, Dictionary<string, int>> ToJSON()
    {
        return null!;
    }
}