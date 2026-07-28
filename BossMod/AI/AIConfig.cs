namespace BossMod.AI;

[ConfigDisplay(Name = "AI 設定（AI 非常實驗性，風險自負！）", Order = 7)]
sealed class AIConfig : ConfigNode
{
    [PropertyDisplay("在伺服器資訊列顯示狀態")]
    public bool ShowDTR = false;

    [PropertyDisplay("顯示 AI 介面")]
    public bool DrawUI = false;

    [PropertyDisplay("以焦點目標為主人")]
    public bool FocusTargetMaster = false;

    [PropertyDisplay("把按鍵廣播到其他視窗", tooltip: "Can cause hitching on some computers. Only enable it if it is actually needed! It is only useful for multiboxers.")]
    public bool BroadcastToSlaves = false;

    [PropertyDisplay("跟隨小隊位置")]
    public int FollowSlot = 0;

    [PropertyDisplay("禁止使用技能")]
    public bool ForbidActions = false;

    [PropertyDisplay("手動選取目標")]
    public bool ManualTarget = false;

    [PropertyDisplay("禁止移動")]
    public bool ForbidMovement = false;

    [PropertyDisplay("戰鬥中跟隨")]
    public bool FollowDuringCombat = true;

    [PropertyDisplay("王戰模組運作時跟隨")]
    public bool FollowDuringActiveBossModule = true;

    [PropertyDisplay("非戰鬥時跟隨")]
    public bool FollowOutOfCombat = false;

    [PropertyDisplay("跟隨目標")]
    public bool FollowTarget = true;

    [PropertyDisplay("跟隨目標時的期望站位")]
    [PropertyCombo(["Any", "Flank", "Rear", "Front"])]
    public Positional DesiredPositional = Positional.Any;

    [PropertyDisplay("與隊友位置的最大距離")]
    public float MaxDistanceToSlot = 1f;

    [PropertyDisplay("與目標的最大距離")]
    public float MaxDistanceToTarget = 2.6f;

    [PropertyDisplay("與判定範圍的最小距離")]
    public float MinDistance = default;

    [PropertyDisplay("與禁區的期望距離")]
    public float PreferredDistance = default;

    [PropertyDisplay("啟用自動掛機", tooltip: "Enables auto AFK if out of combat. While AFK AI will not use autorotation or target anything")]
    public bool AutoAFK = false;

    [PropertyDisplay("自動掛機計時", tooltip: "Time in seconds out of combat until AFK mode enables. Any movement will reset timer or disable AFK mode if already active.")]
    public float AFKModeTimer = 10f;

    [PropertyDisplay("停用障礙物地圖載入", tooltip: "Might be required to be enabled for some some content such as deep dungeons.")]
    public bool DisableObstacleMaps = false;

    [PropertyDisplay("移動判斷延遲", tooltip: "Only change this at your own risk and keep this value low! Too high and it won't move in time for some mechanics. Make sure to readjust the value for different content.")]
    public double MoveDelay = default;

    [PropertyDisplay("騎乘時待機")]
    public bool ForbidAIMovementMounted = false;

    [PropertyDisplay("把斜線指令回顯到聊天視窗")]
    public bool EchoToChat = true;

    public string? AIAutorotPresetName;
}
