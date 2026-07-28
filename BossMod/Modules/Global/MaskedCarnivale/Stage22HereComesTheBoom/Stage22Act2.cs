namespace BossMod.Global.MaskedCarnivale.Stage22.Act2;

public enum OID : uint
{
    Boss = 0x26FE, //R=3.75
    ArenaGrenade = 0x26FC, //R=1.2
    ArenaGasBomb = 0x26FD, //R=1.2
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 6499, // Boss->player, no cast, single-target

    ScaldingScolding = 14903, // Boss->self, 4.0s cast, range 8+R 120-degree cone
    Sap1 = 14906, // Boss->location, 3.0s cast, range 8 circle
    Sap2 = 14907, // Helper->location, 7.0s cast, range 8 circle
    BombshellDrop = 14905, // Boss->self, 2.0s cast, single-target
    Ignition = 15040, // Boss->self, 4.0s cast, range 50 circle
    Fulmination = 14901, // ArenaGrenade->self, no cast, range 50+R circle, wipe if failed to kill grenade in one hit or boss finishes casting Ignition when grenade is still alive
    Flashthoom = 14902, // ArenaGasBomb->self, 6.0s cast, range 6+R circle
    Burst = 14904 // Boss->self, 20.0s cast, range 50 circle
}

sealed class Sap(BossModule module) : Components.SimpleAOEGroups(module, [(uint)AID.Sap1, (uint)AID.Sap2], 8f);
sealed class ScaldingScolding(BossModule module) : Components.SimpleAOEs(module, (uint)AID.ScaldingScolding, new AOEShapeCone(11.75f, 60f.Degrees()));
sealed class Flashthoom(BossModule module) : Components.SimpleAOEs(module, (uint)AID.Flashthoom, 7.2f);
sealed class Ignition(BossModule module) : Components.RaidwideCast(module, (uint)AID.Ignition, "Wipe if Grenade is not killed yet, otherwise Raidwide");

sealed class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        hints.Add($"{Module.PrimaryActor.Name} 戰鬥中會召喚手榴彈與瓦斯彈。\n和第 1 幕一樣，每顆手榴彈都要一擊打掉，否則會滅團。\n用「黏舌」把瓦斯彈拉到王身上來打斷狂暴。\n王剩約 50% 血時可以開始自爆連段。\n（「弱化」→「厲齒」→「月笛」→「終極針」）");
    }
}

sealed class Hints2(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var grenades = Module.Enemies((uint)OID.ArenaGrenade);
        var countg = grenades.Count;
        if (countg != 0)
        {
            for (var i = 0; i < countg; ++i)
            {
                var grenade = grenades[i];
                if (!grenade.IsDead)
                {
                    hints.Add($"{grenade.Name} 必須一擊打掉，否則會滅團！它有 543 血。");
                    break;
                }
            }
        }
        var bombs = Module.Enemies((uint)OID.ArenaGasBomb);
        var countb = bombs.Count;
        if (countb != 0)
        {
            for (var i = 0; i < countb; ++i)
            {
                var bomb = bombs[i];
                if (!bomb.IsDead)
                {
                    hints.Add($"用「黏舌」把 {bomb.Name} 拉到王身上以打斷狂暴！");
                    return;
                }
            }
        }
    }
}

sealed class Stage22Act2States : StateMachineBuilder
{
    public Stage22Act2States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Sap>()
            .ActivateOnEnter<Ignition>()
            .ActivateOnEnter<ScaldingScolding>()
            .ActivateOnEnter<Flashthoom>()
            .ActivateOnEnter<Hints2>()
            .DeactivateOnEnter<Hints>();
    }
}

[ModuleInfo(BossModuleInfo.Maturity.Verified, Contributors = "Malediktus", GroupType = BossModuleInfo.GroupType.MaskedCarnivale, GroupID = 632, NameID = 8123, SortOrder = 2)]
public sealed class Stage22Act2 : BossModule
{
    public Stage22Act2(WorldState ws, Actor primary) : base(ws, primary, Layouts.ArenaCenter, Layouts.CircleSmall)
    {
        ActivateComponent<Hints>();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor);
        Arena.Actors(Enemies((uint)OID.ArenaGrenade), Colors.Object);
        Arena.Actors(Enemies((uint)OID.ArenaGasBomb), Colors.Object);
    }
}
