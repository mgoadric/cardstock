namespace CardStock.FreezeFrame.Tree.Declare;

public class DeclareParent(DeclareNode[] declares) : DeclareNode
{
    private readonly DeclareNode[] _declares = declares;

    public void Declare(GameContext context)
    {
        foreach (DeclareNode node in _declares)
        {
            node.Declare(context);
        }
    }
}