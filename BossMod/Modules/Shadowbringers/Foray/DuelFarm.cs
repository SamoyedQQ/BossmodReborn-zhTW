using Dalamud.Bindings.ImGui;
using System.Reflection;

namespace BossMod.Shadowbringers.Foray;

[AttributeUsage(AttributeTargets.Field)]
public sealed class DuelAttribute(uint nameID, uint prepNameID, uint fateID = default) : Attribute
{
    public uint NameID => nameID;
    public uint PrepNameID => prepNameID;
    public uint FateID => fateID;

    public string Label => $"{ModuleViewer.BNpcName(nameID)} ({ModuleViewer.BNpcName(prepNameID)})";
}

[ConfigDisplay(Name = "波茲雅單挑刷取", Parent = typeof(ShadowbringersConfig))]
public class DuelFarmConfig : ConfigNode
{
    [PropertyDisplay("搜尋可拉怪的最大範圍")]
    [PropertySlider(20, 100, Speed = 0.1f)]
    public float MaxPullDistance = 30f;

    [PropertyDisplay("一次最多拉幾隻怪（0 表示不限）")]
    [PropertySlider(0, 30, Speed = 0.1f)]
    public int MaxPullCount = 10;

    [PropertyDisplay("顯示自動刷怪視窗")]
    public bool ShowAutoFarmWindow = false;

    public bool AssistMode;
}

public abstract class DuelFarm<Duel> : ZoneModule where Duel : struct, Enum
{
    protected static readonly DuelFarmConfig globalConfig = Service.Config.Get<DuelFarmConfig>();

    public readonly string Zone;

    private readonly EventSubscriptions _subscriptions;

    private static DuelAttribute? GetAttr(Enum nm) => nm.GetType().GetField(nm.ToString())?.GetCustomAttribute<DuelAttribute>();
    private static uint GetFateID(Enum nm) => GetAttr(nm)?.FateID ?? 0;
    private static uint GetPrepID(Enum nm) => GetAttr(nm)?.PrepNameID ?? 0;

    protected abstract Duel FarmTarget { get; set; }

    protected DuelFarm(WorldState ws, string zone) : base(ws)
    {
        _subscriptions = new(ws.Client.FateInfo.Subscribe(OnFateSpawn));
        Zone = zone;
    }

    private void OnFateSpawn(ClientState.OpFateInfo fate)
    {
        if (GetFateID(FarmTarget) == fate.FateID)
            FarmTarget = default;
    }

    protected override void Dispose(bool disposing)
    {
        _subscriptions.Dispose();
        base.Dispose(disposing);
    }

    public override bool WantDrawExtra() => globalConfig.ShowAutoFarmWindow;

    public override string WindowName() => $"{Zone}###Bozja module";

    protected virtual void AddAIHints(int playerSlot, Actor player, AIHints hints) { }

    public override void CalculateAIHints(int playerSlot, Actor player, AIHints hints)
    {
        AddAIHints(playerSlot, player, hints);

        var farmNameID = GetPrepID(FarmTarget);
        var farmMax = globalConfig.MaxPullCount;
        var farmRange = globalConfig.MaxPullDistance;

        if (farmMax > 0)
        {
            var count = 0;
            var countTargets = hints.PotentialTargets.Count;
            for (var i = 0; i < countTargets; ++i)
            {
                var e = hints.PotentialTargets[i];
                if (e.Priority >= 0)
                {
                    ++count;
                    if (count >= farmMax)
                        return;
                }
            }
        }

        if (farmNameID == 0)
            return;

        // only need to check "undesirable" targets, as mobs already attacking party members will be handled by autofarm
        static bool canTarget(AIHints.Enemy enemy) => enemy.Priority == AIHints.Enemy.PriorityUndesirable && (!globalConfig.AssistMode || enemy.Actor.InCombat);

        foreach (var e in hints.PotentialTargets.Where(t => t.Actor.NameID == farmNameID))
        {
            if (canTarget(e) && (e.Actor.Position - player.Position).LengthSq() <= farmRange * farmRange)
            {
                e.Priority = 0;

                var wePull = !e.Actor.InCombat;

                if (wePull && (hints.ForcedTarget == null || (hints.ForcedTarget.Position - player.Position).LengthSq() > (e.Actor.Position - player.Position).LengthSq()))
                    hints.ForcedTarget = e.Actor;
            }
        }
    }

    public override void DrawExtra()
    {
        var tar = FarmTarget;
        if (UICombo.Enum("Prep", ref tar, t => GetAttr(t)?.Label ?? t.ToString()))
            FarmTarget = tar;

        ImGui.Spacing();

        var modified = false;

        ImGui.SetNextItemWidth(200);
        modified |= ImGui.DragFloat("搜尋新怪的最大距離", ref globalConfig.MaxPullDistance, 1, 20, 120);
        ImGui.SetNextItemWidth(200);
        modified |= ImGui.DragInt("最多同時拉幾隻怪（設為 0 表示不限）", ref globalConfig.MaxPullCount, 1, 0, 30);
        modified |= ImGui.Checkbox("協助模式（只攻擊已進入戰鬥的怪）", ref globalConfig.AssistMode);

        if (modified)
            globalConfig.Modified.Fire();
    }
}

[ConfigDisplay(Name = "波茲雅", Parent = typeof(DuelFarmConfig))]
public class BozjaFarmConfig : ConfigNode
{
    public BozjaDuel FarmTarget = BozjaDuel.None;
}

public enum BozjaDuel : uint
{
    None,
    [Duel(9398, 9517, 1601)]
    Gabriel,
    [Duel(9409, 9539, 1608)]
    Lyon,
    [Duel(9695, 9564, 1625)]
    Menenius
}

[ZoneModuleInfo(BossModuleInfo.Maturity.WIP, 735)]
public class Bozja(WorldState ws) : DuelFarm<BozjaDuel>(ws, "Bozja")
{
    private readonly BozjaFarmConfig _config = Service.Config.Get<BozjaFarmConfig>();

    protected override BozjaDuel FarmTarget
    {
        get => _config.FarmTarget;
        set
        {
            _config.FarmTarget = value;
            _config.Modified.Fire();
        }
    }
}

[ConfigDisplay(Name = "扎杜諾爾", Parent = typeof(DuelFarmConfig))]
public class ZadnorFarmConfig : ConfigNode
{
    public ZadnorDuel FarmTarget = ZadnorDuel.None;
}

public enum ZadnorDuel : uint
{
    None,
    [Duel(9958, 10131, 1722)]
    Dabog,
    [Duel(9695, 10138, 1727)]
    Menenius,
    [Duel(9409, 10160, 1739)]
    Lyon
}

[ZoneModuleInfo(BossModuleInfo.Maturity.WIP, 778)]
public class Zadnor(WorldState ws) : DuelFarm<ZadnorDuel>(ws, "Zadnor")
{
    private readonly ZadnorFarmConfig _config = Service.Config.Get<ZadnorFarmConfig>();

    protected override ZadnorDuel FarmTarget
    {
        get => _config.FarmTarget;
        set
        {
            _config.FarmTarget = value;
            _config.Modified.Fire();
        }
    }
}
