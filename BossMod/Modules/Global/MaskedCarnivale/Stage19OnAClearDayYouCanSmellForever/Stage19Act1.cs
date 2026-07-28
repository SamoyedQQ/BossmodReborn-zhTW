namespace BossMod.Global.MaskedCarnivale.Stage19.Act1;

public enum OID : uint
{
    Boss = 0x2727, //R=5.775
    Voidzone = 0x1EA9F9 //R=0.5
}

public enum AID : uint
{
    AutoAttack = 6499, // Boss->player, no cast, single-target

    Reflect = 15073, // Boss->self, 3.0s cast, single-target, boss starts reflecting all melee attacks
    BadBreath = 15074, // Boss->self, 3.5s cast, range 12+R 120-degree cone
    VineProbe = 15075, // Boss->self, 2.5s cast, range 6+R width 8 rect
    OffalBreath = 15076 // Boss->location, 3.5s cast, range 6 circle, interruptible, voidzone
}

sealed class BadBreath(BossModule module) : Components.SimpleAOEs(module, (uint)AID.BadBreath, new AOEShapeCone(17.775f, 60f.Degrees()));
sealed class VineProbe(BossModule module) : Components.SimpleAOEs(module, (uint)AID.VineProbe, new AOEShapeRect(11.775f, 4f));
sealed class OffalBreath(BossModule module) : Components.CastInterruptHint(module, (uint)AID.OffalBreath);
sealed class OffalBreathVoidzone(BossModule module) : Components.VoidzoneAtCastTarget(module, 6f, (uint)AID.OffalBreath, GetVoidzones, 1.6f)
{
    private static Actor[] GetVoidzones(BossModule module)
    {
        var enemies = module.Enemies((uint)OID.Voidzone);
        var count = enemies.Count;
        if (count == 0)
            return [];

        var voidzones = new Actor[count];
        var index = 0;
        for (var i = 0; i < count; ++i)
        {
            var z = enemies[i];
            if (z.EventState != 7)
            {
                voidzones[index++] = z;
            }
        }
        return voidzones[..index];
    }
}

sealed class Reflect(BossModule module) : BossComponent(module)
{
    private bool reflect;
    private bool casting;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Reflect)
        {
            casting = true;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Reflect)
        {
            reflect = true;
            casting = false;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (casting)
        {
            hints.Add("王即將反彈所有魔法傷害！");
        }
        else if (reflect)
        {
            hints.Add("王會反彈所有魔法傷害！"); // TODO: could use an AI hint to never use magic abilities after this is casted
        }
    }
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("戰鬥一開始蕾貝卡會施放「魔法反射」，會把所有魔法傷害反彈回你身上。\n好用的技能：「銳利菜刀」、「飛翔沙丁魚」、「噴墨」（第 2 幕）、\n「金蟬脫殼」（第 2 幕），也可以考慮自爆連段。\n（「弱化」→「厲齒」→「月笛」→「終極針」）");
    }
}

sealed class Stage19Act1States : StateMachineBuilder
{
    public Stage19Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .DeactivateOnEnter<Hints>()
            .ActivateOnEnter<Reflect>()
            .ActivateOnEnter<BadBreath>()
            .ActivateOnEnter<VineProbe>()
            .ActivateOnEnter<OffalBreath>()
            .ActivateOnEnter<OffalBreathVoidzone>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 629, NameID = 8117, SortOrder = 1)]
public sealed class Stage19Act1 : BossModule
{
    public Stage19Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleSmall)
    {
        ActivateComponent<Hints>();
    }
}
