namespace BossMod.Global.MaskedCarnivale.Stage26.Act1;

public enum OID : uint
{
    Boss = 0x2C84, //R=2.55
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 6498, // Boss->player, no cast, single-target

    AlternatePlumage = 18686, // Boss->self, 3.0s cast, single-target, armor up, needs dispel
    RuffledFeathers = 18685, // Boss->player, no cast, single-target
    Gust = 18687, // Boss->location, 2.5s cast, range 3 circle
    CaberToss = 18688 // Boss->player, 5.0s cast, single-target, interrupt or wipe
}

public enum SID : uint
{
    VulnerabilityDown = 63, // Boss->Boss, extra=0x0
    Windburn = 269 // Boss->player, extra=0x0
}

sealed class Gust(BossModule module) : Components.SimpleAOEs(module, (uint)AID.Gust, 3f);
sealed class AlternatePlumage(BossModule module) : Components.CastHint(module, (uint)AID.AlternatePlumage, "Prepare to dispel buff");
sealed class CaberToss(BossModule module) : Components.CastInterruptHint(module, (uint)AID.CaberToss);

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add($"{Module.PrimaryActor.Name} 會施放「換羽」，讓他幾乎免疫傷害。\n用「詭異音波」驅散它。「擲木樁」一定要打斷，否則會滅團。\n另外第 2 幕建議帶「金蟬脫殼」與土系魔法。");
    }
}

sealed class Hints2(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Module.PrimaryActor.FindStatus((uint)SID.VulnerabilityDown) != null)
        {
            hints.Add($"用「詭異音波」驅散 {Module.PrimaryActor.Name}！");
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus((uint)SID.Windburn) != null)
        {
            hints.Add("你中了風傷！用「金蟬脫殼」解掉。");
        }
    }
}

sealed class Stage26Act1States : StateMachineBuilder
{
    public Stage26Act1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CaberToss>()
            .ActivateOnEnter<Gust>()
            .ActivateOnEnter<AlternatePlumage>()
            .ActivateOnEnter<Hints2>()
            .DeactivateOnEnter<Hints>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 695, NameID = 9230, SortOrder = 1)]
public sealed class Stage26Act1 : BossModule
{
    public Stage26Act1(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }
}
