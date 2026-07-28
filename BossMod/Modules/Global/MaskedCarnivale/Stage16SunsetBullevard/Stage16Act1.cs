namespace BossMod.Global.MaskedCarnivale.Stage16.Act1;

public enum OID : uint
{
    Boss = 0x26F2 //R=3.2
}

public enum AID : uint
{
    AutoAttack = 6497 // Boss->player, no cast, single-target
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("獨眼巨人移動很慢，但被追上就會被秒殺。\n拉著牠們跑，或用自爆連段解決（「蟾蜍油」→「厲齒」→\n「月笛」→「即刻詠唱」→「自爆」）。\n如果第 1 幕沒用自爆連段，第 2 幕就可以改帶終極針連段。\n（「弱化」→「厲齒」→「月笛」→「終極針」）\n第 2 幕強烈建議帶「鑽石背」。");
    }
}

sealed class Stage16Act1States : StateMachineBuilder
{
    public Stage16Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .DeactivateOnEnter<Hints>()
            .Raw.Update = () => AllDeadOrDestroyed((uint)OID.Boss);
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 626, NameID = 8112, SortOrder = 1)]
public sealed class Stage16Act1 : BossModule
{
    public Stage16Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }

    protected override bool CheckPull() => IsAnyActorInCombat((uint)OID.Boss);
}
