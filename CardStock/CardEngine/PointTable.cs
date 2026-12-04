namespace CardStock.CardEngine;

public interface PointTable
{
    Dictionary<string, Dictionary<string, int>> ToJSON();
    int GetScore(Card c);
}