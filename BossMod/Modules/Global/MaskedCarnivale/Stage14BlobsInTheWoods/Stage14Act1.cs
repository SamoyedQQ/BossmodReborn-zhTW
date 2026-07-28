namespace BossMod.Global.MaskedCarnivale.Stage14.Act1;

public enum OID : uint
{
    Boss = 0x271D //R=2.0
}

public enum AID : uint
{
    TheLastSong = 14756 // Boss->self, 6.0s cast, range 60 circle
}

sealed class LastSong(BossModule module) : Components.CastLineOfSightAOEComplex(module, (uint)AID.TheLastSong, Layouts.Layout2CornersBlockers);

sealed class LastSongHint(BossModule module) : BossComponent(module)
{
    public bool Casting;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.TheLastSong)
        {
            Casting = true;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.TheLastSong)
        {
            Casting = false;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Casting)
        {
            hints.Add("躲到路障後面！");
        }
    }
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("這些史萊姆死後會開始詠唱「終曲」。\n「終曲」不會直接致命，但傷害很高並會讓你沉默，記得找掩護！\n第 2 幕強烈建議帶「浮空移動」。\n史萊姆抗鈍擊類近戰傷害（例如「正義飛踢」）。");
    }
}

sealed class Stage14Act1States : StateMachineBuilder
{
    public Stage14Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .DeactivateOnEnter<Hints>()
            .ActivateOnEnter<LastSong>()
            .ActivateOnEnter<LastSongHint>()
            .Raw.Update = () => AllDeadOrDestroyed((uint)OID.Boss) && !module.FindComponent<LastSongHint>()!.Casting;
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 624, NameID = 8108, SortOrder = 1)]
public sealed class Stage14Act1 : BossModule
{
    public Stage14Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.Layout2Corners)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }

    protected override bool CheckPull() => IsAnyActorInCombat((uint)OID.Boss);
}
