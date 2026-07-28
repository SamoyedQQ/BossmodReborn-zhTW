namespace BossMod.Global.MaskedCarnivale.Stage11.Act2;

public enum OID : uint
{
    Boss = 0x2719 //R=1.2
}

public enum AID : uint
{
    Fulmination = 14583 // 2719->self, 23.0s cast, range 60 circle
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("和上一幕一樣，但這次有 4 顆炸彈。用「黏舌」把它們拉到中央，\n再用任何範圍攻擊持續打斷。它們怕風、抗火。");
    }
}

sealed class Stage11Act2States : StateMachineBuilder
{
    public Stage11Act2States(BossModule module) : base(module)
    {
        TrivialPhase()
            .DeactivateOnEnter<Hints>()
            .Raw.Update = () => AllDeadOrDestroyed((uint)OID.Boss);
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 621, NameID = 2280, SortOrder = 2)]
public sealed class Stage11Act2 : BossModule
{
    public Stage11Act2(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.Layout4Quads)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }

    protected override bool CheckPull() => IsAnyActorInCombat((uint)OID.Boss);
}
