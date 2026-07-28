namespace BossMod;

[ConfigDisplay(Name = "王戰模組與雷達", Order = 1)]
public sealed class BossModuleConfig : ConfigNode
{
    // boss module settings
    [PropertyDisplay("模組載入所需的最低成熟度", tooltip: "Some modules will have the \"WIP\" status and will not automatically load unless you change this")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.Contributed;

    [PropertyDisplay("允許模組自動使用技能", tooltip: "Example: modules can automatically use anti-knockback abilities before a knockback happens")]
    public bool AllowAutomaticActions = true;

    [PropertyDisplay("顯示測試用的雷達與提示視窗", tooltip: "Useful for configuring your radar and hint windows without being inside of a boss encounter", separator: true)]
    public bool ShowDemo = false;

    // radar window settings
    [PropertyDisplay("啟用雷達")]
    public bool Enable = true;

    [PropertyDisplay("鎖定雷達與提示視窗的移動及滑鼠互動")]
    public bool Lock = false;

    [PropertyDisplay("雷達視窗背景透明", tooltip: "Removes the black window around the radar; this will not work if you move the radar to a different monitor")]
    public bool TrishaMode = true;

    [PropertyDisplay("在雷達的場地加上不透明背景")]
    public bool OpaqueArenaBackground = true;

    [PropertyDisplay("在各種雷達標記上顯示外框與陰影")]
    public bool ShowOutlinesAndShadows = true;

    [PropertyDisplay("雷達場地縮放倍率", tooltip: "Scale of the arena inside of the radar window")]
    [PropertySlider(0.1f, 10, Speed = 0.1f, Logarithmic = true)]
    public float ArenaScale = 1;

    [PropertyDisplay("雷達元素粗細縮放倍率", tooltip: "Globally scales the outline thickness of radar elements")]
    [PropertySlider(0.1f, 10, Speed = 0.1f, Logarithmic = true)]
    public float ThicknessScale = 1;

    [PropertyDisplay("讓雷達跟著鏡頭方向旋轉")]
    public bool RotateArena = true;

    [PropertyDisplay("關閉地圖旋轉時，把地圖轉 180°")]
    public bool FlipArena = false;

    [PropertyDisplay("為旋轉預留額外的雷達空間", tooltip: "If you are using the above setting, you can give the radar extra space on the sides before the edges are clipped in order to account for rotating your camera during an encounter or to give the cardinal directions space.")]
    [PropertySlider(1, 2, Speed = 0.1f, Logarithmic = true)]
    public float SlackForRotations = 1.5f;

    [PropertyDisplay("在雷達顯示場地邊界")]
    public bool ShowBorder = true;

    [PropertyDisplay("玩家有危險時改變場地邊界顏色", tooltip: "Changes the white border to red when you are standing somewhere you are likely to be hit by a mechanic")]
    public bool ShowBorderRisk = true;

    [PropertyDisplay("在雷達顯示方位名稱")]
    public bool ShowCardinals = false;

    [PropertyDisplay("方位文字大小")]
    [PropertySlider(0.1f, 100, Speed = 1)]
    public float CardinalsFontSize = 17f;

    [PropertyDisplay("標記文字大小")]
    [PropertySlider(0.1f, 100, Speed = 1)]
    public float WaymarkFontSize = 22f;

    [PropertyDisplay("角色三角形縮放倍率")]
    [PropertySlider(0.1f, 10, Speed = 0.1f)]
    public float ActorScale = 1f;

    [PropertyDisplay("在雷達顯示標記")]
    public bool ShowWaymarks = false;

    [PropertyDisplay("永遠顯示所有存活的隊員")]
    public bool ShowIrrelevantPlayers = false;

    [PropertyDisplay("在雷達上為未上色的玩家套用職能顏色")]
    public bool ColorPlayersBasedOnRole = false;

    [PropertyDisplay("永遠顯示被焦點鎖定的隊員", separator: true)]
    public bool ShowFocusTargetPlayer = false;

    // hint window settings
    [PropertyDisplay("在獨立視窗顯示文字提示", tooltip: "Separates the radar window from the hints window, allowing you to reposition the hints window")]
    public bool HintsInSeparateWindow = false;

    [PropertyDisplay("讓獨立提示視窗透明")]
    public bool HintsInSeparateWindowTransparent = false;

    [PropertyDisplay("顯示機制順序與計時提示")]
    public bool ShowMechanicTimers = true;

    [PropertyDisplay("顯示全體攻擊提示")]
    public bool ShowGlobalHints = true;

    [PropertyDisplay("顯示玩家提示與警告", separator: true)]
    public bool ShowPlayerHints = true;

    // misc. settings
    [PropertyDisplay("在遊戲世界中顯示移動提示", tooltip: "Not used very much, but can show you arrows in the game world to indicate where to move for certain mechanics")]
    public bool ShowWorldArrows = false;

    [PropertyDisplay("顯示近戰距離指示")]
    public bool ShowMeleeRangeIndicator = false;

    [PropertyDisplay("最大載入距離", tooltip: "Maximum load distance in yalms")]
    [PropertySlider(0.1f, 500f, Speed = 0.1f, Logarithmic = true)]
    public float MaxLoadDistance = 500f;
}
