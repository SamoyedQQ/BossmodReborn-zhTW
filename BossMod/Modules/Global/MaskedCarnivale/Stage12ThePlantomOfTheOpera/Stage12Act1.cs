namespace BossMod.Global.MaskedCarnivale.Stage12.Act1;

public enum OID : uint
{
    Boss = 0x271A //R=0.8
}

public enum AID : uint
{
    Seedvolley = 14750 // Boss->player, no cast, single-target
}

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add("這一關建議帶「冰棘」與「投擲炸彈」。\n玫瑰怪一變得有攻擊性，就用「冰棘」秒掉它們。\n第 2 幕的海德諾拉怕水、抗土系魔法。");
    }
}

sealed class Stage12Act1States : StateMachineBuilder
{
    public Stage12Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .DeactivateOnEnter<Hints>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 622, NameID = 8103, SortOrder = 1)]
public sealed class Stage12Act1 : BossModule
{
    public Stage12Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss));
    }
}
