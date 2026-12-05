using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;

namespace CardStock.FreezeFrame.Tree.Actions.Nodes;

public class CreateTeamActionNode : ActionSupplierNode
{
    private readonly RecycleParser.TeamcreateContext _context;

    public CreateTeamActionNode(RecycleParser.TeamcreateContext context)
    {
        this._context = context;
    }

    public GameAction GetAction(GameContext ctx)
    {
        return new CreateTeamAction(_ProcessTeamCreate(
            _context, _context is null ? ctx.Game().players.Length : _context.teams().Length, _context is null
        ), ctx.Game(), ctx.Script());
    }

    /*
        Ripped from game iterator; cachable I THINK
    */
    private static List<List<int>> _ProcessTeamCreate(RecycleParser.TeamcreateContext? context, int teamCount, bool individual)
    {
        var ret = new List<List<int>>();

        if (!individual)
        {
            for (int i = 0; i < teamCount; i++)
            {
                ret.Add([]);
                foreach (var p in context!.teams(i).INTNUM())
                {
                    int t = int.Parse(p.GetText());
                    ret[i].Add(t);
                    //Console.WriteLine(t);
                }
            }
        }
        else
        {
            for (int i = 0; i < teamCount; i++)
            {
                ret.Add([i + 1]);
            }
        }

        return ret;
    }
}