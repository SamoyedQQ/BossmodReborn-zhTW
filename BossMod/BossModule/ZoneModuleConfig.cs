namespace BossMod;

[ConfigDisplay(Name = "完整任務自動化", Order = 6)]
public sealed class ZoneModuleConfig : ConfigNode
{
    [PropertyDisplay("區域模組載入所需的成熟度")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.Contributed;

    [PropertyDisplay("啟用任務戰鬥／單人任務的自動執行")]
    public bool EnableQuestBattles = false;

    [PropertyDisplay("在遊戲世界中畫出路徑點")]
    public bool ShowWaypoints = false;

    [PropertyDisplay("使用位移技移動（速涂、後跳等）")]
    public bool UseDash = true;

    [PropertyDisplay("鎖定區域模組視窗的移動及滑鼠互動")]
    public bool Lock = false;

    [PropertyDisplay("讓區域模組視窗透明", tooltip: "Removes the black window around zone module windows; this will not work if you move the radar to a different monitor")]
    public bool TransparentMode = false;
}
