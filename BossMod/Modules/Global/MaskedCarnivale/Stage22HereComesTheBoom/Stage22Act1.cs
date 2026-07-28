namespace BossMod.Global.MaskedCarnivale.Stage22.Act1;

public enum OID : uint
{
    Boss = 0x26FC, //R=1.2
    BossAct2 = 0x26FE //R=3.75, needed for pullcheck, otherwise it activates additional modules in act2
}

public enum AID : uint
{
    Fulmination = 14901 // Boss->self, no cast, range 50+R circle, wipe if failed to kill grenade in one hit
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add($"第 1 幕很簡單。每顆手榴彈都要一擊打掉，否則會滅團。\n裝備不好的話可以考慮用「千針」。\n第 2 幕應該帶「黏舌」。第 2 幕在剩約 50% 血時可以開始自爆連段。\n（「弱化」→「厲齒」→「月笛」→「終極針」）");
    }
}

sealed class Hints2(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add($"每顆手榴彈都要一擊打掉，否則會滅團。它們有 543 血。");
    }
}

sealed class Stage22Act1States : StateMachineBuilder
{
    public Stage22Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Hints2>()
            .DeactivateOnEnter<Hints>()
            .Raw.Update = () => AllDeadOrDestroyed((uint)OID.Boss);
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 632, NameID = 8122, SortOrder = 1)]
public sealed class Stage22Act1 : BossModule
{
    public Stage22Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }

    protected override bool CheckPull()
    {
        return !IsAnyActorTargetable((uint)OID.BossAct2) && Raid.Player()!.LastFrameMovement != default && IsAnyActorTargetable((uint)OID.Boss); // they die in one hit
    }
}
