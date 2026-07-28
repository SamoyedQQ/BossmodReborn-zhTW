namespace BossMod.Global.MaskedCarnivale.Stage21.Act1;

public enum OID : uint
{
    Boss = 0x272F //R=0.45
}

public enum AID : uint
{
    Blizzard = 14267, // Boss->player, 1.0s cast, single-target
    VoidBlizzard = 15063, // Boss->player, 6.0s cast, single-target
    Icefall = 15064 // Boss->location, 2.5s cast, range 5 circle
}

sealed class Icefall(BossModule module) : Components.SimpleAOEs(module, (uint)AID.Icefall, 5f);
sealed class VoidBlizzard(BossModule module) : Components.CastInterruptHint(module, (uint)AID.VoidBlizzard);

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("第 1 幕相當簡單。用「飛翔沙丁魚」打斷「虛無冰結」，危險就去掉大半。\n小惡魔怕火系魔法。\n第 2 幕在剩約 50% 血時可以開始自爆連段。\n（「弱化」→「厲齒」→「月笛」→「終極針」）");
    }
}

sealed class Hints2(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("小惡魔怕火系魔法、抗冰系。\n用「飛翔沙丁魚」打斷「虛無冰結」。");
    }
}

sealed class Stage21Act1States : StateMachineBuilder
{
    public Stage21Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<VoidBlizzard>()
            .ActivateOnEnter<Icefall>()
            .ActivateOnEnter<Hints2>()
            .DeactivateOnEnter<Hints>()
            .Raw.Update = () => AllDeadOrDestroyed((uint)OID.Boss);
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 631, NameID = 8120, SortOrder = 1)]
public sealed class Stage21Act1 : BossModule
{
    public Stage21Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }

    protected override bool CheckPull() => IsAnyActorInCombat((uint)OID.Boss);
}
