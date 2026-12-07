using System.Diagnostics;
using Antlr4.Runtime.Tree;
using CardStock.CardEngine;
using CardStock.FreezeFrame.Actions;
using CardStock.FreezeFrame.Tree.Actions;
using CardStock.FreezeFrame.Tree.Actions.Nodes;
using CardStock.FreezeFrame.Tree.Aggregation;
using CardStock.FreezeFrame.Tree.Aggregation.Aggregates;
using CardStock.FreezeFrame.Tree.Awards;
using CardStock.FreezeFrame.Tree.Booleans;
using CardStock.FreezeFrame.Tree.Cards;
using CardStock.FreezeFrame.Tree.Cards.Attributes;
using CardStock.FreezeFrame.Tree.Cards.List;
using CardStock.FreezeFrame.Tree.Cards.Locations;
using CardStock.FreezeFrame.Tree.Cards.Storage;
using CardStock.FreezeFrame.Tree.Choice;
using CardStock.FreezeFrame.Tree.Stage;
using CardStock.FreezeFrame.Tree.Collections;
using CardStock.FreezeFrame.Tree.Declare;
using CardStock.FreezeFrame.Tree.Declare.Types;
using CardStock.FreezeFrame.Tree.Game;
using CardStock.FreezeFrame.Tree.Game.Players;
using CardStock.FreezeFrame.Tree.Game.Teams;
using CardStock.FreezeFrame.Tree.Numbers;
using CardStock.FreezeFrame.Tree.Numbers.Operands;
using CardStock.FreezeFrame.Tree.Numbers.State;
using CardStock.FreezeFrame.Tree.Storage;
using CardStock.FreezeFrame.Tree.Strings;

namespace CardStock.FreezeFrame.Tree;

public class GameTree
{
    private readonly RecycleParser.GameContext tree;

    public DeclareParent Declare { get; }
    public ActionSupplierNode? PlayerSetup { get; }
    public MultiGameActionNode Setup { get; }
    public IReadOnlyList<FlowNode> TopLevel { get; }
    public IntNode Score { get; }
    public int ScoreMultiplier { get; }

    public GameTree(RecycleParser.GameContext tree)
    {
        this.tree = tree;
        Declare = CreateDeclareNodes();
        (PlayerSetup, Setup) = BuildSetupNodes(tree.setup());

        var top = new List<FlowNode>();
        for (int i = 3; i < tree.ChildCount - 2; ++i)
        {
            top.Add(BuildFlowNode(tree.GetChild(i)));
        }
        TopLevel = top;

        Score = BuildIntNode(tree.scoring().@int());
        ScoreMultiplier = tree.scoring().GetChild(2).GetText() == "min" ? -1 : 1;
    }

    private static FlowNode BuildFlowNode(IParseTree node)
    {
        switch (node)
        {
            case RecycleParser.StageContext stage:
                {
                    return BuildStageNode(stage);
                }
            case RecycleParser.MultiactionContext multi when IsChoice(multi):
                {
                    return new ChoiceFlowNode(BuildChoiceBlockNode(multi));
                }
            case RecycleParser.MultiactionContext multi:
                {
                    return new MultiactionFlowNode(BuildChoiceNode(multi));
                }
            case RecycleParser.SetupContext:
            case RecycleParser.DeclareContext:
                {
                    return SkipFlowNode.Instance;
                }
            default:
                {
                    throw new InvalidOperationException(node.GetType() + " is not a substage!!");
                }
        }
    }

    private static FlowNode BuildStageNode(RecycleParser.StageContext stage)
    {
        var children = new List<FlowNode>();
        for (int i = 4; i < stage.ChildCount - 1; ++i)
        {
            children.Add(BuildFlowNode(stage.GetChild(i)));
        }

        var end = stage.endcondition()?.boolean();
        return new StageFlowNode(
            stage.GetChild(2).GetText() == "player" ? FlowKind.Player : FlowKind.Team,
            end is null ? null : BuildBooleanNode(end),
            children
        );
    }

    private static bool IsChoice(RecycleParser.MultiactionContext multi)
    {
        return multi.ChildCount > 1 && multi.GetChild(1).GetText() == "choice";
    }

    private static ChoiceBlockNode BuildChoiceBlockNode(RecycleParser.MultiactionContext multi)
    {
        var condacts = multi.condact().Select(BuildChoiceNode).ToList();

        return new ChoiceBlockNode(condacts);
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.CondactContext condact)
    {
        ChoiceNode body = condact.action() is not null
            ? BuildChoiceNode(condact.action())
            : BuildChoiceNode(condact.multiaction2());

        return condact.boolean() is null ? body : new ConditionalChoiceNode(BuildBooleanNode(condact.boolean()), body);
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.Multiaction2Context multi)
    {
        if (multi.agg() is not null)
        {
            return BuildChoiceNode(multi.agg());
        }
        else if (multi.let() is not null)
        {
            return BuildChoiceNode(multi.let());
        }

        return new SequenceChoiceNode(multi.condact().Select(BuildChoiceNode).ToList());
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.MultiactionContext multi)
    {
        if (multi.agg() is not null)
        {
            return BuildChoiceNode(multi.agg());
        }
        else if (multi.let() is not null)
        {
            return BuildChoiceNode(multi.let());
        }

        if (IsChoice(multi))
        {
            throw new Exception("Invalid! Cannot be nested in multiaction.");
        }

        return new SequenceChoiceNode(multi.condact().Select(BuildChoiceNode).ToList());
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.ActionContext action)
    {
        if (action.agg() is not null)
        {
            return BuildChoiceNode(action.agg());
        }
        return new ActionChoiceNode(BuildActionNode(action));
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.AggContext agg)
    {
        var collection = BuildCollectionNode(agg.collection());
        var variable = agg.var().GetText();
        var body = BuildChoiceNode(agg.condact());

        return agg.GetChild(1).GetText() == "any"
            ? new AnyChoiceNode(collection, variable, body)
            : new AllChoiceNode(collection, variable, body);
    }

    private static ChoiceNode BuildChoiceNode(RecycleParser.LetContext let)
    {
        var value = BuildTypedNode(let.typed());
        var variable = let.var().GetText();

        if (let.multiaction() is not null)
        {
            return new LetChoiceNode(value, variable, BuildChoiceNode(let.multiaction()), LetBody.Multiaction);
        }
        if (let.action() is not null)
        {
            return new LetChoiceNode(value, variable, BuildChoiceNode(let.action()), LetBody.Action);
        }

        return new LetChoiceNode(value, variable, BuildChoiceNode(let.condact()), LetBody.Condact);
    }

    private static ObjectProviderNode<object> BuildTypedNode(RecycleParser.TypedContext typed)
    {
        if (typed.@int() is not null)
        {
            return new IntValueNode(BuildIntNode(typed.@int()));
        }
        else if (typed.boolean() is not null)
        {
            return new BoolValueNode(BuildBooleanNode(typed.boolean()));
        }
        else if (typed.str() is not null)
        {
            return new StringValueNode(BuildStringNode(typed.str()));
        }
        else if (typed.collection() is not null)
        {
            return new CollectionValueNode(BuildCollectionNode(typed.collection()));
        }

        Console.WriteLine("Missing a typed expression???");
        throw new NotSupportedException();
    }

    private DeclareParent CreateDeclareNodes()
    {
        List<DeclareNode> declares = new();

        foreach (var context in tree.declare())
        {
            declares.Add(BuildDeclareNode(context));
        }

        return new(declares.ToArray());
    }

    private static (ActionSupplierNode?, MultiGameActionNode) BuildSetupNodes(RecycleParser.SetupContext setup)
    {
        ActionSupplierNode? players = null;
        List<ActionSupplierNode> collection = new();

        if (setup.playercreate() is not null)
        {
            var create = setup.playercreate();
            if (create.@int() is not null)
            {
                players = new PlayerCreateNode(BuildIntNode(create.@int()));
            }
            else
            {
                // Where is the int?
                Console.WriteLine("Number of players not defined!!!");
                throw new Exception();
            }
        }

        collection.Add(new CreateTeamActionNode(setup.teamcreate()));

        if (setup.deckcreate() is not null)
        {
            var decks = setup.deckcreate();

            foreach (var deck in decks)
            {
                collection.Add(BuildCreateDeckNode(deck));
            }
        }

        if (setup.repeat() is not null)
        {
            List<MultiGameActionNode> lst = new()
            {
                new MultiActionSupplierNode(collection)
            };

            foreach (var rep in setup.repeat())
            {
                if (CheckDeckRepeat(rep))
                {
                    lst.Add(BuildRepeats(rep));
                }
                else
                {
                    Console.WriteLine("Invalid call to repeat for deck creation!!!");
                    throw new InvalidDataException();
                }
            }

            return (players, new JoinMultiActionsNode(lst));
        }

        return (players, new MultiActionSupplierNode(collection));
    }

    private static MultiGameActionNode BuildRepeats(RecycleParser.RepeatContext rep)
    {
        List<MultiGameActionNode> collection = new();

        if (rep.@int() is not null)
        {
            collection.Add(new RepeatActionNode(
                BuildIntNode(rep.@int()), BuildActionNode(rep.action())
            ));
        }
        else if (rep.moveaction() is not null)
        {
            var card = BuildCardNode(rep.moveaction().card()[0]);
            var next = BuildCardNode(rep.moveaction().card()[1]);

            collection.Add(new MoveAllActionNode(
                card, new CardMoveNode(card, next)
            ));
        }
        else if (rep.removeaction() is not null)
        {
            var first = BuildCardNode(rep.removeaction().card());

            collection.Add(new CardForgetAllNode(
                first, new CardForgetNode(first)
            ));
        }
        else
        {
            Console.WriteLine("Invalid Repeat action.");
            throw new NotImplementedException();
        }

        return new JoinMultiActionsNode(collection);
    }

    private static CreatePointMapNode BuildCreatePointMapNode(RecycleParser.InitpointsContext ctx)
    {
        var awards = ctx.awards();
        var storage = BuildPointStorageNode(ctx.pointstorage());
        AwardNode[] nodes = new AwardNode[awards.Length];

        for (int i = 0; i < nodes.Length; i++)
        {
            var award = awards[i];
            IntNode reward = BuildIntNode(award.@int());
            var subawards = award.subaward();
            SubAwardNode[] subs = new SubAwardNode[subawards.Length];

            for (int j = 0; j < subs.Length; j++)
            {
                var sub = subawards[j];

                subs[j] = new SubAwardNode(
                    BuildStringNode(sub.str()[0]),
                    BuildStringNode(sub.str()[1])
                );
            }

            nodes[i] = new AwardNode(
                reward, subs
            );
        }

        return new CreatePointMapNode(
            storage, nodes
        );
    }

    private static MultiGameActionNode BuildActionNode(RecycleParser.ActionContext action)
    {
        List<ActionSupplierNode> collection = new();

        if (action.teamcreate() is not null)
        {
            var create = new CreateTeamActionNode(action.teamcreate());
            collection.Add(create);
        }
        else if (action.initpoints() is not null)
        {
            CreatePointMapNode pointMap = BuildCreatePointMapNode(action.initpoints());
            collection.Add(pointMap);
        }
        else if (action.moveaction() is not null)
        {
            var c = action.moveaction().card();

            var move = new CardMoveNode(
                BuildCardNode(c[0]),
                BuildCardNode(c[1])
            );

            collection.Add(move);
        }
        else if (action.swapaction() is not null && action.swapaction().card().Length > 0)
        {
            var card = action.swapaction().card();
            var swap = new CardSwapActionNode(
                BuildCardNode(card[0]),
                BuildCardNode(card[1])
            );

            collection.Add(swap);
        }
        else if (action.swapaction() is not null && action.swapaction().basecstorage().Length > 0)
        {
            var storage = action.swapaction().basecstorage();

            var swap = new SwapAllActionNode(
                BuildSubLocationNode(storage[0]),
                BuildSubLocationNode(storage[1])
            );

            collection.Add(swap);
        }
        else if (action.shuffleaction() is not null)
        {
            if (action.shuffleaction().cstorage().Length == 1)
            {
                collection.Add(new CardShuffleActionNode(
                    BuildLocationNode(action.shuffleaction().cstorage()[0])
                ));
            }
            else
            {
                Console.WriteLine("Faro shuffle not implemented");
                throw new NotImplementedException();
            }
        }
        else if (action.setaction() is not null)
        {
            var set = new SetIntActionNode(
                BuildIntStorageNode(action.setaction().rawstorage()),
                BuildIntNode(action.setaction().@int())
            );

            collection.Add(set);
        }
        else if (action.setstraction() is not null)
        {
            var setstr = action.setstraction();

            var set = new SetStrActionNode(
                BuildStrStorageNode(setstr.strstorage()),
                BuildStringNode(setstr.str())
            );

            collection.Add(set);
        }
        else if (action.incaction() is not null)
        {
            var inc = action.incaction();

            var act = new IncActionNode(
                BuildIntStorageNode(inc.rawstorage()),
                inc.@int() is not null ? BuildIntNode(inc.@int()) : IntNode.Literal(1)
            );

            collection.Add(act);
        }
        else if (action.decaction() is not null)
        {
            var dec = action.decaction();

            var act = new DecActionNode(
                BuildIntStorageNode(dec.rawstorage()),
                dec.@int() is not null ? BuildIntNode(dec.@int()) : IntNode.Literal(1)
            );

            collection.Add(act);
        }
        else if (action.cycleaction() is not null)
        {
            var cycle = action.cycleaction();
            OwnerNode<Owner>? node = null;

            if (cycle.whop() is not null)
            {
                node = BuildWhoPlayerNode(cycle.whop());
            }
            else if (cycle.varp() is not null)
            {
                node = BuildPlayerVarNode(cycle.varp());
            }
            else
            {
                throw new Exception("bad code!");
            }

            if (cycle.GetChild(1).GetText().Equals("next"))
            {
                collection.Add(new CycleNextActionNode(node));
            }
            else
            {
                collection.Add(new CycleCurrentActionNode(node));
            }
        }
        else if (action.deckcreate() is not null)
        {
            collection.Add(BuildCreateDeckNode(action.deckcreate()));
        }
        else if (action.turnaction() is not null)
        {
            collection.Add(new PassTurnNode());
        }
        else if (action.copyaction() is not null)
        {
            var c = action.copyaction().card();
            var locOne = BuildCardNode(c[0]);
            var locTwo = BuildCardNode(c[1]);

            var act = new CardRememberNode(locOne, locTwo);

            collection.Add(act);
        }
        else if (action.removeaction() is not null)
        {
            var t = new CardForgetNode(
                BuildCardNode(action.removeaction().card())
            );

            collection.Add(t);
        }
        else if (action.repeat() is not null)
        {
            return BuildRepeats(action.repeat());
        }

        return new MultiActionSupplierNode(collection);
    }

    private static bool CheckDeckRepeat(RecycleParser.RepeatContext reps)
    {
        if (reps.action().deckcreate() is not null)
        {
            return true;
        }
        else if (reps.action().repeat() is not null)
        {
            return CheckDeckRepeat(reps.action().repeat());
        }
        return false;
    }

    private static CreateCardsActionNode BuildCreateDeckNode(RecycleParser.DeckcreateContext deck)
    {
        var loc = BuildLocationNode(deck.cstorage());
        var tree = BuildCardTreeNode(deck.deck());

        if (deck.str() is not null)
        {
            return new CreateCardsActionNode(loc, tree, BuildStringNode(deck.str()));
        }
        else
        {
            return new CreateCardsActionNode(loc, tree, StringNode.Literal("DEFAULT"));
        }
    }

    private static CardTreeNode BuildCardTreeNode(RecycleParser.DeckContext deck)
    {
        BasicAttributeNode[] nodes = new BasicAttributeNode[deck.attribute().Length];

        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i] = new BasicAttributeNode(
                $"combo{i}",
                BuildAttributeNode(deck.attribute(i))
            );
        }

        return new CardTreeNode(
            nodes
        );
    }

    private static CardAttributeNode BuildAttributeNode(RecycleParser.AttributeContext attr)
    {
        if (attr.attribute()[0].attribute().Length == 0)
        {
            var terminalTitle = attr.namegr()[0];
            var subNode = attr.attribute()[0];

            var trueCount = (subNode.ChildCount - 3) / 2 + 1;

            SingleCardAttributeNode[] attributes = new SingleCardAttributeNode[trueCount];

            for (int i = 0; i < trueCount; ++i)
            {
                attributes[i] = new NamedSingleAttributeNode(terminalTitle.GetText(), subNode.namegr(i).GetText());
            }

            return new TopLevelAttributeNode(attributes);
        }
        else
        {
            var terminalTitle = attr.namegr()[0];
            var children = attr.attribute();

            DirectAttributeNode[] nested = new DirectAttributeNode[children.Length];

            for (int i = 0; i < children.Length; i++)
            {
                var sub = children[i];
                var childs = new List<CardAttributeNode>();

                foreach (var att in sub.attribute())
                {
                    childs.Add(BuildAttributeNode(att));
                }

                nested[i] = new DirectAttributeNode(
                    terminalTitle.GetText(),
                    sub.namegr()[0].GetText(),
                    new WrappedAttributeNode(childs.ToArray())
                );
            }

            return new SingleWrappedAttributeNode(nested);
        }
    }

    private static OwnerNode<Owner> BuildOwnerVarNode(RecycleParser.VaroContext context)
    {
        return new OwnerVarNode(context.GetText());
    }

    private static OwnerNode<Owner> BuildOwnerNode(RecycleParser.WhoContext context)
    {
        if (context.whop() is not null)
        {
            return BuildWhoPlayerNode(context.whop());
        }
        else if (context.whot() is not null)
        {
            return BuildWhoTeamNode(context.whot());
        }

        Console.WriteLine("Unknown Who portion.");
        throw new Exception();
    }

    // DONE
    private static IntStorageNode BuildIntStorageNode(RecycleParser.RawstorageContext intSto)
    {
        OwnerNode<Owner> who = FirstPlayerNode.INSTANCE;

        if (intSto.who() is not null)
        {
            who = BuildOwnerNode(intSto.who());
        }
        else if (intSto.varo() is not null)
        {
            who = BuildOwnerVarNode(intSto.varo());
        }

        return new(who, BuildStringNode(intSto.str()));
    }

    private static CardSubLocationNode BuildSubLocationNode(RecycleParser.BasecstorageContext stor)
    {
        CCType prefix = ProcessLocDesc(stor.locdesc());
        OwnerNode<Owner> player = BuildPreLocNode(stor.locpre());
        StringNode name = BuildStringNode(stor.str());

        if (stor.@int().Length > 0)
        {
            return new CardSubLocationNode(prefix, player, name, BuildIntNode(stor.@int()[0]));
        }
        else
        {
            return new CardSubLocationNode(prefix, player, name);
        }
    }

    private static CardLocNode BuildLocationNode(RecycleParser.CstorageContext context)
    {
        if (context.unionof() is not null)
        {
            var locs = BuildLocationsNode(
                context.unionof().cstorage(), context.unionof().aggcs()
            );

            return new CardLocUnionNode(locs);
        }
        else if (context.intersectof() is not null)
        {
            var locs = BuildLocationsNode(context.intersectof().cstorage(), context.intersectof().aggcs());

            return new CardIntersectLocationNode(locs, context.intersectof().cstorage().Length);
        }
        else if (context.disjunctionof() is not null)
        {
            var locs = BuildLocationsNode(context.disjunctionof().cstorage(), context.disjunctionof().aggcs());

            return new CardDisjunctionLocationNode(locs);
        }
        else if (context.filter() is not null)
        {
            return BuildCStorageFilterNode(context.filter());
        }
        else if (context.basecstorage() is not null)
        {
            return BuildSubLocationNode(context.basecstorage());
        }
        else if (context.memstorage() is not null)
        {
            var identifier = context.memstorage().GetChild(1).GetText();
            var resultingSet = BuildCStorageCollectionNode(context.memstorage().cstoragecollection());

            return identifier switch
            {
                "top" or "bottom" => new CardMemoryStorageNode(resultingSet, IntNode.ZERO, identifier),
                _ => new CardMemoryStorageNode(resultingSet, IntNode.Literal(int.Parse(identifier)), identifier)
            };
        }
        else if (context.sequence() is not null)
        {
            var locs = BuildLocationNode(context.sequence().cstorage());
            var count = BuildIntNode(context.sequence().@int());

            return new CardSequenceLocationNode(locs, count, context.sequence().GetChild(1).GetText() == "top");
        }
        else if (context.runsequence() is not null)
        {
            var locs = BuildLocationNode(context.runsequence().cstorage());
            var points = BuildPointStorageNode(context.runsequence().pointstorage());
            var minSize = BuildIntNode(context.runsequence().@int());

            return new CardRunSequenceLocationNode(
                locs, points, minSize, context.runsequence().GetChild(2).GetText() == "bottom"
            );
        }
        else if (context.varcs() is not null)
        {
            return new CardStorageVarNode(context.varcs().GetText());
        }
        else
        {
            Console.WriteLine("Card Location reference not defined.");
            throw new NotSupportedException();
        }
    }

    private static PointStorageNode BuildPointStorageNode(RecycleParser.PointstorageContext point)
    {
        OwnerNode<Owner> who = new FirstPlayerNode();
        if (point.who() is not null)
        {
            who = BuildOwnerNode(point.who());
        }
        else if (point.varo() is not null)
        {
            who = BuildOwnerVarNode(point.varo());
        }


        StringNode node = BuildStringNode(point.str());

        return new PointStorageNode(who, node);
    }

    // DONE
    private static CardLocNode BuildCardNode(RecycleParser.CardContext card)
    {
        if (card.maxof() is not null)
        {
            var scoring = BuildPointStorageNode(card.maxof().pointstorage());
            var coll = BuildLocationNode(card.maxof().cstorage());

            return new CardMaxLocationNode(scoring, coll);
        }
        else if (card.minof() is not null)
        {
            var scoring = BuildPointStorageNode(card.minof().pointstorage());
            var coll = BuildLocationNode(card.minof().cstorage());

            return new CardMinLocationNode(scoring, coll);
        }
        else if (card.varcard() is not null)
        {
            return new VarCardNode(card.varcard().GetText());
        }
        else if (card.cstorage() is not null)
        {
            _ = Enum.TryParse(card.GetChild(1).GetText().ToUpper(), out CardLocTypes locType);
            var loc = BuildLocationNode(card.cstorage());
            IntNode? node = null;

            if (card.@int() is not null)
            {
                node = BuildIntNode(card.@int());
            }

            return new CardCStorageNode(loc, node, locType);
        }

        Console.WriteLine("Invalid Card definition");
        throw new NotSupportedException();
    }

    // DONE
    private static StringCardAttNode BuildStringCardAttNode(RecycleParser.CardattContext context)
    {
        var loc = BuildCardNode(context.card());
        var key = BuildStringNode(context.str());

        return new(key, loc);
    }

    // DONE
    private static StringStorageNode BuildStrStorageNode(RecycleParser.StrstorageContext sto)
    {
        OwnerNode<Owner> who = FirstPlayerNode.INSTANCE;

        if (sto.who() is not null)
        {
            who = BuildOwnerNode(sto.who());
        }
        else if (sto.varo() is not null)
        {
            who = BuildOwnerVarNode(sto.varo());
        }

        return new(who, BuildStringNode(sto.str()));
    }

    // DONE
    private static StringNode BuildStringNode(RecycleParser.StrContext str)
    {
        if (str.namegr() is not null)
        {
            return new StringLiteralNode(str.namegr().GetText());
        }
        else if (str.cardatt() is not null)
        {
            return BuildStringCardAttNode(str.cardatt());
        }
        else if (str.vars() is not null)
        {
            return new StringVarNode(str.vars().GetText());
        }
        else if (str.strstorage() is not null)
        {
            return BuildStrStorageNode(str.strstorage());
        }
        else
        {
            Console.WriteLine("This is not a string...");
            throw new InvalidDataException();
        }
    }

    // DONE
    private static VarPlayerNode BuildPlayerVarNode(RecycleParser.VarpContext varp)
    {
        return new VarPlayerNode(varp.GetText());
    }

    // DONE
    private static PlayerNode BuildWhoPlayerNode(RecycleParser.WhopContext who)
    {
        if (who.owner() is not null)
        {
            var loc = BuildCardNode(who.owner().card());
            return new CardOwnerNode(loc);
        }
        else
        {
            switch (who.GetChild(1).GetText())
            {
                case "current": return new CurrentPlayerNode();
                case "previous": return new PreviousPlayerNode();
                case "next": return new NextPlayerNode();
            }

            if (who.whodesc().@int() is not null)
            {
                return new PlayerIndexNode(BuildIntNode(who.whodesc().@int()));
            }
        }

        Console.WriteLine("Unknown Player description");
        throw new Exception();
    }

    // DONE
    private static TeamNode BuildWhoTeamNode(RecycleParser.WhotContext who)
    {
        if (who.teamp() is not null)
        {
            if (who.teamp().varp() is not null)
            {
                var player = BuildPlayerVarNode(who.teamp().varp());
                return new PlayerTeamNode(player);
            }
            else
            {
                var player = BuildWhoPlayerNode(who.teamp().whop());
                return new PlayerTeamNode(player);
            }
        }
        else
        {
            switch (who.GetChild(1).GetText())
            {
                case "current": return new CurrentTeamNode();
                case "next": return new NextTeamNode();
                case "previous": return new PreviousTeamNode();
            }

            if (who.whodesc().@int() is not null)
            {
                return new TeamIndexNode(BuildIntNode(who.whodesc().@int()));
            }
        }

        Console.WriteLine("Unknown Team Description.");
        throw new Exception();
    }


    private static CollectionNode BuildCollectionNode(RecycleParser.CollectionContext collection)
    {
        string text = collection.GetText();
        if (text == "player")
        {
            return new PlayerCollectionNode();
        }
        else if (text == "team")
        {
            return new TeamCollectionNode();
        }
        else if (collection.varc() is not null)
        {
            return new CollectionVariableNode(collection.varc().GetText());
        }
        else if (collection.cstorage() is not null)
        {
            var loc = BuildLocationNode(collection.cstorage());

            return new CardCStorageEnumerableNode(loc);
        }
        else if (collection.strcollection() is not null)
        {
            string line = collection.strcollection().GetText();
            char[] delimiter = [','];
            line = line.Replace("(", string.Empty);
            line = line.Replace(")", string.Empty);
            var newlst = line.Split(delimiter);

            return new StringCollectionNode(newlst);
        }
        else if (collection.cstoragecollection() is not null)
        {
            return BuildCStorageCollectionNode(collection.cstoragecollection());
        }
        else if (collection.whot() is not null)
        {
            var team = BuildWhoTeamNode(collection.whot());

            return new TeamPlayersNode(team);
        }
        else if (collection.range() is not null)
        {
            var i = collection.range().@int();

            return new IntRangeNode(
                BuildIntNode(i[0]),
                BuildIntNode(i[1])
            );
        }
        else if (collection.filter() is not null)
        {
            // need new case for cstoragecollection 
            if (collection.filter().collection() is not null &&
                collection.filter().collection().cstoragecollection() is not null)
            {
                return BuildCStorageCollectionFilterNode(collection.filter());
            }

            // Only do this if it is a collection filter
            else if (collection.filter().collection() is not null &&
                collection.filter().collection().cstorage() is not null)
            {
                var filter = BuildCStorageFilterNode(collection.filter());
                return filter;
            }

            else
            {
                return BuildCollectionFilterNode(collection.filter());
            }
        }
        else if (collection.other() is not null)
        {
            return BuildOtherOwnersNode(collection.other());
        }
        else
        {
            Console.WriteLine("Processing collection type: UNKNOWN.");
            throw new Exception();
        }
    }

    private static OwnerListNode<Owner> BuildOtherOwnersNode(RecycleParser.OtherContext context)
    {
        return new PlayerListNode();
    }

    private static CollectionNode BuildCollectionFilterNode(RecycleParser.FilterContext filter)
    {
        if (filter.collection() is not null)
        {
            return new CollectionFilterNode(
                BuildCollectionNode(filter.collection()),
                BuildBooleanNode(filter.boolean()),
                filter.var().GetText()
            );
        }
        else
        {
            throw new Exception("filter's collection is null! bad!");
        }
    }

    private static CardLocNode BuildCStorageFilterNode(RecycleParser.FilterContext filter)
    {
        CardListNode? _list = null;

        if (filter.collection().cstorage() is not null)
        {
            CardLocNode node = BuildLocationNode(filter.collection().cstorage());

            _list = new CardLocListNode(node);
        }
        else if (filter.collection().varc() is not null)
        {
            Debug.WriteLine("Filter: variable collection");

            _list = new CardListVarNode(filter.collection().varc().GetText());
        }
        else
        {
            Console.WriteLine("Filter is missing required pieces");
            throw new NotSupportedException();
        }

        if (_list is not null)
        {
            return new CardCStorageFilterNode(_list, BuildBooleanNode(filter.boolean()), filter.var().GetText());
        }
        else
        {
            throw new Exception("This is a test. Why is this like this in BuildCSTorageFIlterNode!?");
        }
    }

    // DONE
    private static CardLocsNode BuildCStorageCollectionFilterNode(RecycleParser.FilterContext filter)
    {
        if (filter.collection().cstoragecollection() is not null)
        {
            var cstorage = BuildCStorageCollectionNode(filter.collection().cstoragecollection());

            return new CardCstorageCollectionFilterNode(
                cstorage, BuildBooleanNode(filter.boolean()), filter.var().GetText()
            );
        }
        else
        {
            Console.WriteLine("Card Storage Collection Filter missing collection???");
            throw new NotSupportedException();
        }
    }

    // DONE
    private static GenericIterableAggNode<object> BuildIterateAggNode(RecycleParser.CollectionContext coll, RecycleParser.VarContext var, ObjectProviderNode<object> provider)
    {
        var stor = BuildCollectionNode(coll);

        return new GenericIterableAggNode<object>(stor, var.GetText(), provider);
    }

    // DONE
    private static CardLocsNode BuildAggCStorageNode(RecycleParser.AggcsContext context)
    {
        var iter = new GenericIterableAggNode<CardLocReference>(
            BuildCollectionNode(context.collection()),
            context.var().GetText(),
            new LocationProviderNode(BuildLocationNode((RecycleParser.CstorageContext)context.GetChild(4)))
        );

        return new CardAggCStorageNode(iter);
    }

    // DONE
    private static CardLocsNode BuildLocationsNode(RecycleParser.CstorageContext[] cstorage, RecycleParser.AggcsContext context)
    {
        if (cstorage.Length > 0)
        {
            CardLocNode[] nodes = new CardLocNode[cstorage.Length];

            for (int i = 0; i < cstorage.Length; i++)
            {
                nodes[i] = BuildLocationNode(cstorage[i]);
            }

            return new CardLocsJoinerNode(nodes);
        }
        else
        {

            return BuildAggCStorageNode(context);
        }
    }

    // DONE
    private static CardCStoragePartitionNode BuildPartitionNode(RecycleParser.PartitionContext part)
    {
        var allLocs = BuildLocationsNode(part.cstorage(), part.aggcs());
        var key = BuildStringNode(part.str());

        return new CardCStoragePartitionNode(allLocs, key);
    }

    // DONE
    private static CardLocsNode BuildCStorageCollectionNode(RecycleParser.CstoragecollectionContext cstorage)
    {
        if (cstorage.subset() is not null)
        {
            var loc = BuildLocationNode(cstorage.subset().cstorage());

            return new CardCStorageSubsetNode(loc);
        }
        else if (cstorage.partition() is not null)
        {
            return BuildPartitionNode(cstorage.partition());
        }
        else if (cstorage.run() is not null)
        {
            var run = cstorage.run();

            var locs = BuildLocationNode(run.cstorage());
            var points = BuildPointStorageNode(run.pointstorage());
            var minSize = BuildIntNode(run.@int());

            return new CardCStorageRunNode(locs, points, minSize, run.GetChild(2).GetText());
        }
        else if (cstorage.aggcs() is not null)
        {
            return BuildAggCStorageNode(cstorage.aggcs());
        }
        else if (cstorage.varcsc() is not null)
        {
            string key = cstorage.varcsc().GetText();

            return new CardCStorageCollectionVarNode(key);
        }
        else if (cstorage.indexed() is not null)
        {
            var indexed = cstorage.indexed();
            CCType prefix = ProcessLocDesc(indexed.locdesc());
            OwnerNode<Owner> owner = BuildPreLocNode(indexed.locpre());
            StringNode name = BuildStringNode(indexed.str());

            return new CardCStorageIndexedNode(owner, name, prefix);
        }

        Console.WriteLine("Invalid Card Collection definition.");
        throw new NotSupportedException();
    }

    // DONE
    private static OwnerNode<Owner> BuildPreLocNode(RecycleParser.LocpreContext context)
    {
        if (context.GetText() == "game")
        {
            return new FirstPlayerNode();
        }
        else if (context.whop() is not null)
        {
            return BuildWhoPlayerNode(context.whop());
        }
        else
        {
            return BuildOwnerVarNode(context.varo());
        }
    }

    // DONE
    private static CCType ProcessLocDesc(RecycleParser.LocdescContext locdesc)
    {
        return locdesc.GetText() switch
        {
            "vloc" => CCType.VISIBLE,
            "iloc" => CCType.INVISIBLE,
            "hloc" => CCType.HIDDEN,
            "oloc" => CCType.OTHERS,
            "mem" => CCType.MEMORY,
            _ => CCType.VIRTUAL,
        };
    }

    // DONE
    private static IntNode BuildIntNode(RecycleParser.IntContext node)
    {
        if (node.intgr() is not null)
        {
            return new IntLiteralNode(node.GetInt());
        }
        else if (node.rawstorage() is not null)
        {
            return BuildIntStorageNode(node.rawstorage());
        }
        else if (node.pid() is not null)
        {
            if (node.pid().varp() is not null)
            {
                var owner = BuildPlayerVarNode(node.pid().varp());
                return new IntOwnerIdAdapter(owner);
            }
            else
            {
                var owner = BuildWhoPlayerNode(node.pid().whop());
                return new IntOwnerIdAdapter(owner);
            }
        }
        else if (node.tid() is not null)
        {
            return new IntOwnerIdAdapter(BuildWhoTeamNode(node.tid().whot()));
        }
        else if (node.@sizeof() is not null)
        {
            var loc = BuildCollectionNode(node.@sizeof().collection());
            return new IntSizeOfNode(loc);
        }
        else if (node.mult() is not null)
        {
            IntNode[] nodes = new IntNode[node.mult().@int().Length];

            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = BuildIntNode(node.mult().@int()[i]);
            }

            return new IntMultiplyNode(nodes);
        }
        else if (node.subtract() is not null)
        {
            return new IntSubtractionNode(
                BuildIntNode(node.subtract().@int()[0]),
                BuildIntNode(node.subtract().@int()[1])
            );
        }
        else if (node.mod() is not null)
        {
            return new IntModNode(
                BuildIntNode(node.mod().@int()[0]),
                BuildIntNode(node.mod().@int()[1])
            );
        }
        else if (node.divide() is not null)
        {
            return new IntDivisionNode(
                BuildIntNode(node.divide().@int()[0]),
                BuildIntNode(node.divide().@int()[1])
            );
        }
        else if (node.@add() is not null)
        {
            IntNode[] nodes = new IntNode[node.@add().@int().Length];

            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = BuildIntNode(node.@add().@int()[i]);
            }

            return new IntAdditionNode(nodes);
        }
        else if (node.exponent() is not null)
        {
            return new IntExponentNode(
                BuildIntNode(node.exponent().@int()[0]),
                BuildIntNode(node.exponent().@int()[1])
            );
        }
        else if (node.fibonacci() is not null)
        {
            return new IntFibNode(
                BuildIntNode(node.fibonacci().@int())
            );
        }
        else if (node.triangular() is not null)
        {
            return new IntTriangularNode(
                BuildIntNode(node.triangular().@int())
            );
        }
        else if (node.random() is not null)
        {
            var i = node.random().@int();
            var int1 = BuildIntNode(i[0]);
            if (node.random().GetChild(4) is not null)
            {
                var int2 = BuildIntNode(i[1]);

                return new IntRandomNode(int1, int2);
            }
            else
            {
                return new IntRandomNode(int1, null);
            }
        }
        else if (node.sum() is not null)
        {
            var scoring = BuildPointStorageNode(node.sum().pointstorage());
            var coll = BuildLocationNode(node.sum().cstorage());

            return new IntSumScoreNode(coll, scoring);
        }
        else if (node.scoremax() is not null)
        {
            var scoring = BuildPointStorageNode(node.scoremax().pointstorage());
            var coll = BuildLocationNode(node.scoremax().cstorage());

            return new IntScoreMaxNode(coll, scoring);
        }
        else if (node.scoremin() is not null)
        {
            var scoring = BuildPointStorageNode(node.scoremin().pointstorage());
            var coll = BuildLocationNode(node.scoremin().cstorage());

            return new IntScoreMinNode(coll, scoring);
        }
        else if (node.score() is not null)
        {
            var scoring = BuildPointStorageNode(node.score().pointstorage());
            var card = BuildCardNode(node.score().card());

            return new IntCardScoreNode(card, scoring);
        }
        else if (node.vari() is not null)
        {
            return new IntVarNode(node.vari().GetText());
        }
        else if (node.aggi() is not null)
        {
            return BuildIntAggregateStorageNode(node.aggi());
        }
        else
        {
            Console.WriteLine("Undefined Int Expression.");
            throw new InvalidDataException();
        }
    }

    /// TODO: Fix this maybe? it might be wrong.
    private static IntAggregateStorageNode BuildIntAggregateStorageNode(RecycleParser.AggiContext agg)
    {
        var iter = new GenericIterableAggNode<StorageReference<int>>(
            BuildCollectionNode(agg.collection()),
            agg.var().GetText(),
            new IntStorageProviderNode(BuildIntStorageNode((RecycleParser.RawstorageContext)agg.GetChild(4)))
        );

        return new IntAggregateStorageNode(iter);
    }

    // DONE
    private static BooleanNode BuildBooleanNode(RecycleParser.BooleanContext ctx)
    {
        if (ctx.intop() != null)
        {
            var intop = ctx.intop();
            var intOne = ctx.@int(0);
            var intTwo = ctx.@int(1);

            if (intop.EQOP() != null)
            {
                string text = intop.EQOP().GetText();
                if (text == "==")
                {
                    return new BooleanIntEqNode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
                else if (text == "!=")
                {
                    return new BooleanIntNotEqNode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
            }
            else if (intop.COMPOP() != null)
            {
                string text = intop.COMPOP().GetText();
                if (text == ">")
                {
                    return new BooleanRTNode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
                else if (text == ">=")
                {
                    return new BooleanRTENode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
                else if (text == "<")
                {
                    return new BooleanLTNode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
                else if (text == "<=")
                {
                    return new BooleanLTENode(
                        BuildIntNode(intOne),
                        BuildIntNode(intTwo)
                    );
                }
            }
        }
        else if (ctx.UNOP() != null)
        {
            return new BooleanNotNode(
                BuildBooleanNode(ctx.boolean()[0])
            );
        }
        else if (ctx.BOOLOP() != null)
        {
            string text = ctx.BOOLOP().GetText();
            BooleanNode[] nodes = new BooleanNode[ctx.boolean().Length];

            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = BuildBooleanNode(ctx.boolean()[i]);
            }

            if (text == "or")
            {
                return new BooleanOrNode(nodes);
            }
            else
            {
                return new BooleanAndNode(nodes);
            }
        }
        else if (ctx.EQOP() is not null)
        {
            BooleanNode? node = null;
            /*bool eq = false;

            if (ctx.EQOP().GetText() == "==")
            {
                eq = true;
            }*/

            if (ctx.str().Length > 0)
            {
                node = new BooleanStrEqNode(
                    BuildStringNode(ctx.str()[0]),
                    BuildStringNode(ctx.str()[1])
                );
            }
            else if (ctx.card().Length > 0)
            {
                var b = ctx.card();

                node = new BooleanCardEqNode(
                    BuildCardNode(ctx.card()[0]),
                    BuildCardNode(ctx.card()[1])
                );
            }
            else if (ctx.whop().Length > 0)
            {
                var b = ctx.whop();

                node = new BooleanWhoEqNode(
                    BuildWhoPlayerNode(b[0]),
                    BuildWhoPlayerNode(b[1])
                );
            }
            else if (ctx.whot().Length > 0)
            {
                var b = ctx.whot();

                node = new BooleanWhoEqNode(
                    BuildWhoTeamNode(b[0]),
                    BuildWhoTeamNode(b[1])
                );
            }

            if (node is not null && ctx.EQOP().GetText() != "==")
            {
                node = new BooleanNotNode(node);
            }

            if (node is null)
            {
                throw new Exception("Invalid boolean null node!");
            }

            return node;
        }
        else if (ctx.aggb() is not null)
        {
            var b = ctx.aggb();
            var iter = new GenericIterableAggNode<bool>(
                BuildCollectionNode(b.collection()),
                b.var().GetText(),
                new BooleanProviderNode(BuildBooleanNode((RecycleParser.BooleanContext)b.GetChild(4)))
            );

            return new BooleanAggNode(iter, b.GetChild(1).GetText());
        }

        throw new NotSupportedException("Failed to process bool");
    }

    // DONE
    private static DeclareNode BuildDeclareNode(RecycleParser.DeclareContext context)
    {
        var typed = context.typed();
        var key = context.var().GetText();

        if (typed.@int() is not null)
        {
            return new DeclareIntNode(key, BuildIntNode(typed.@int()));
        }
        else if (typed.boolean() is not null)
        {
            return new DeclareBoolNode(key, BuildBooleanNode(typed.boolean()));
        }
        else if (typed.str() is not null)
        {
            return new DeclareStringNode(key, BuildStringNode(typed.str()));
        }
        else if (typed.collection() is not null)
        {
            return new DeclareCollectionNode(key, BuildCollectionNode(typed.collection()));
        }

        Console.WriteLine("Missing a typed expression???");
        throw new NotSupportedException();
    }
}