using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Lumina.Excel.Sheets;

namespace BossMod.Global.DeepDungeon;

[ConfigDisplay(Name = "自動深層迷宮（實驗性）", Parent = typeof(ModuleConfig))]
public sealed class AutoDDConfig : ConfigNode
{
    public enum ClearBehavior
    {
        [PropertyDisplay("不要自動選取目標")]
        None,
        [PropertyDisplay("通道開啟時停止")]
        Passage,
        [PropertyDisplay("尚未滿等就打所有東西，滿等後通道開啟即停止")]
        Leveling,
        [PropertyDisplay("打所有東西")]
        All,
    }

    [PropertyDisplay("啟用模組", tooltip: "WARNING: This feature is very experimental and most likely will contain bugs or unintended behavior.\nTo enable this feature in its current state, you must activate 'Work-in-Progress' maturity modules in the `Full Duty Automation` tab.")]
    public bool Enable = true;
    [PropertyDisplay("啟用小地圖")]
    public bool EnableMinimap = true;
    [PropertyDisplay("盡量避開陷阱", tooltip: "Avoid known trap locations sourced from PalacePal data. Does not need PalacePal installed since data is included in BMR. (Traps revealed by a Pomander of Sight will always be avoided regardless of this setting.)")]
    public bool TrapHints = true;
    [PropertyDisplay("自動前往通行之碑")]
    public bool AutoPassage = true;

    [PropertyDisplay("自動選怪行為")]
    public ClearBehavior AutoClear = ClearBehavior.Leveling;

    [PropertyDisplay("非王層不上持續傷害（只影響 BMR 自動循環）")]
    public bool ForbidDOTs = false;

    [PropertyDisplay("拉到幾隻怪就暫停自動移動（0 ＝戰鬥中不移動）")]
    [PropertySlider(0, 15)]
    public int MaxPull = 0;
    [PropertyDisplay("盡量利用地形卡視線擋攻擊")]
    public bool AutoLOS = false;

    [PropertyDisplay("自動前往寶箱")]
    public bool AutoMoveTreasure = true;
    [PropertyDisplay("優先開寶箱，其次才是通行之碑")]
    public bool OpenChestsFirst = false;
    [PropertyDisplay("開啟金寶箱")]
    public bool GoldCoffer = true;
    [PropertyDisplay("開啟銀寶箱")]
    public bool SilverCoffer = true;
    [PropertyDisplay("開啟銅寶箱")]
    public bool BronzeCoffer = true;

    [PropertyDisplay("前往下一層前先探索完所有房間")]
    public bool FullClear = false;

    public BitMask AutoPoms;
    public BitMask AutoMagicite;
    public BitMask AutoDemiclone;

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        foreach (var _ in tree.Node("Automatic pomander usage"))
        {
            ImGui.TextWrapped("當金寶箱裡出現你已經帶不下的魔石時，會使用被標示的魔石。");
            ImGui.TextWrapped("組隊時此功能會停用。");

            for (var i = 1; i < (int)PomanderID.Count; i++)
                using (ImRaii.PushId($"pom{i}"))
                {
                    var row = Service.LuminaRow<DeepDungeonItem>((uint)i)!.Value;
                    var wrap = Service.Texture.GetFromGameIcon(row.Icon).GetWrapOrEmpty();
                    var scale = new Vector2(32, 32) * ImGuiHelpers.GlobalScale;
                    ImGui.Image(wrap.Handle, scale, new Vector2(0, 0), tintCol: AutoPoms[i] ? new(1, 1, 1, 1) : new(1, 1, 1, 0.4f));
                    if (ImGui.IsItemClicked())
                    {
                        AutoPoms.Toggle(i);
                        Modified.Fire();
                    }
                    if (ImGui.IsItemHovered())
                        ImGui.SetTooltip(row.Name.ToString());
                    if (i % 8 > 0)
                        ImGui.SameLine();
                }

            ImGui.Text(""); // undo last sameline
        }
    }
}
