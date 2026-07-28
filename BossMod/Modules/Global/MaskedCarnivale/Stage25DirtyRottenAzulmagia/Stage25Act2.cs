namespace BossMod.Global.MaskedCarnivale.Stage25.Act2;

public enum OID : uint
{
    Boss = 0x267F, //R=1.2
    BlazingAngon = 0x2682, //R=0.6
    Helper = 0x233C
}

public enum AID : uint
{
    RepellingSpray = 14768, // Boss->self, 2.0s cast, single-target, boss reflectss magic attacks
    ApocalypticBolt = 14766, // Boss->self, 3.0s cast, range 50+R width 8 rect
    BlazingAngon = 14769, // Boss->location, 1.0s cast, single-target
    Burn = 14776, // BlazingAngon->self, 6.0s cast, range 50+R circle
    TheRamsVoice = 14763, // Boss->self, 3.5s cast, range 8 circle
    TheDragonsVoice = 14764, // Boss->self, 3.5s cast, range 6-30 donut
    ApocalypticRoar = 14767 // Boss->self, 5.0s cast, range 35+R 120-degree cone
}

public enum SID : uint
{
    RepellingSpray = 556, // Boss->Boss, extra=0x64
    Doom = 910 // Boss->player, extra=0x0
}

sealed class ApocalypticBolt(BossModule module) : Components.SimpleAOEs(module, (uint)AID.ApocalypticBolt, new AOEShapeRect(51.2f, 4f));
sealed class ApocalypticRoar(BossModule module) : Components.SimpleAOEs(module, (uint)AID.ApocalypticRoar, new AOEShapeCone(36.2f, 60f.Degrees()));
sealed class TheRamsVoice(BossModule module) : Components.SimpleAOEs(module, (uint)AID.TheRamsVoice, 8f);
sealed class TheDragonsVoice(BossModule module) : Components.SimpleAOEs(module, (uint)AID.TheDragonsVoice, new AOEShapeDonut(6f, 30f));

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add($"這一幕 {Module.PrimaryActor.Name} 會反彈所有魔法攻擊。\n他也會召喚小怪，必須盡快處理，否則牠們會不斷放全體攻擊。\n這些小怪免疫魔法與火屬性攻擊。");
    }
}

sealed class Hints2(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var angons = Module.Enemies((uint)OID.BlazingAngon);
        var count = angons.Count;
        if (count != 0)
        {
            for (var i = 0; i < count; ++i)
            {
                var angon = angons[i];
                if (!angon.IsDead)
                {
                    hints.Add($"打掉 {angon.Name}！使用火屬性以外的物理攻擊。");
                    break;
                }
            }
        }
        if (Module.PrimaryActor.FindStatus((uint)SID.RepellingSpray) != null)
        {
            hints.Add($"{Module.PrimaryActor.Name} 會反彈所有魔法傷害！");
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus((uint)SID.Doom) != null)
        {
            hints.Add("你中了死宣！用「金蟬脫殼」解掉，或趕快結束這一幕。");
        }
    }
}

sealed class Stage25Act2States : StateMachineBuilder
{
    public Stage25Act2States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ApocalypticBolt>()
            .ActivateOnEnter<ApocalypticRoar>()
            .ActivateOnEnter<TheRamsVoice>()
            .ActivateOnEnter<TheDragonsVoice>()
            .ActivateOnEnter<Hints2>()
            .DeactivateOnEnter<Hints>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 635, NameID = 8129, SortOrder = 2)]
public sealed class Stage25Act2 : BossModule
{
    public Stage25Act2(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleBig)
    {
        ActivateComponent<Hints>();
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.BlazingAngon => 1,
                (uint)OID.Boss => 0, // TODO: ideally Azulmagia should only be attacked with physical abilities in this act
                _ => 0
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor);
        Arena.Actors(Enemies((uint)OID.BlazingAngon), Colors.Object);
    }
}
