namespace BossMod;

[ConfigDisplay(Name = "技能微調", Order = 4)]
public sealed class ActionTweaksConfig : ConfigNode
{
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PropertyDisplay("移除瞬發技能因延遲產生的額外動作鎖（請看提示！）", tooltip: "Do NOT use with XivAlexander or NoClippy - this should automatically disable itself if they are detected, but double check first!")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("動作鎖最大模擬延遲（請看提示！）", tooltip: "Configures the maximum simulated delay in milliseconds when using animation lock removal - this is required and cannot be reduced to zero. Setting this to 20ms will enable triple-weaving when using autorotation. The minimum setting to remove triple-weaving is 26ms. The minimum of 20ms has been accepted by FFLogs and should not cause issues with your logs.")]
    [PropertySlider(20, 50, Speed = 0.1f)]
    public int AnimationLockDelayMax = 20;

    [PropertyDisplay("移除影格率造成的額外冷卻延遲", tooltip: "Dynamically adjusts cooldown and animation locks to ensure queued actions resolve immediately regardless of framerate limitations")]
    public bool RemoveCooldownDelay = false;

    [PropertyDisplay("詠唱中禁止移動", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

    public enum ModifierKey
    {
        [PropertyDisplay("無")]
        None,
        [PropertyDisplay("Control")]
        Ctrl,
        [PropertyDisplay("Alt")]
        Alt,
        [PropertyDisplay("Shift")]
        Shift,
        [PropertyDisplay("滑鼠左鍵＋右鍵")]
        M12
    }

    [PropertyDisplay("詠唱中允許移動時要按住的按鍵", tooltip: "Requires the above setting checked as well", tags: ["slidecast"])]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("目標死亡時自動取消詠唱")]
    public bool CancelCastOnDeadTarget = false;

    [PropertyDisplay("在「熱病」類機制即將觸發時禁止移動與使用技能（設為 0 即停用，否則請依延遲高低調整門檻）。")]
    [PropertySlider(0, 10, Speed = 0.01f)]
    public float PyreticThreshold = 1.0f;

    [PropertyDisplay("自動處理迷向：當實際方向與迷向後方向的夾角大於此門檻時，禁止移動（設為 180 即停用）。")]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180f;

    [PropertyDisplay("使用技能後恢復角色朝向")]
    public bool RestoreRotation = false;

    [PropertyDisplay("對滑鼠停留的目標使用技能")]
    public bool PreferMouseover = false;

    [PropertyDisplay("智慧技能選取", tooltip: "If the usual (mouseover/primary) target is not valid for an action, select the next best target automatically (e.g. co-tank for Shirk)")]
    public bool SmartTargets = true;

    [PropertyDisplay("手動按下的技能使用自訂排隊機制", tooltip: "This setting allows better integration with autorotations and will prevent you from triple-weaving or drifting GCDs if you press a healing ability while autorotation is going on")]
    public bool UseManualQueue = false;

    [PropertyDisplay("盡量避免位移技衝進範圍攻擊", tooltip: "Prevent automatic use of targeted dashes (like WAR Onslaught) if they would move you into a dangerous area. May not work as expected in instances that do not have modules.\n\nThis option will also apply to manually pressed dashes if you have \"Use custom queueing for manually pressed actions\" enabled.")]
    public bool DashSafety = true;

    [PropertyDisplay("把上一個選項套用到所有位移技，而不只是進場技", tooltip: "Includes backdashes (e.g. SAM Yaten), teleports (e.g. NIN Shukuchi), and fixed-length dashes (e.g. DRG Elusive Jump)")]
    public bool DashSafetyExtra = true;

    [PropertyDisplay("自動管理普通攻擊", tooltip: "This setting prevents starting autos early during countdown, starts them automatically at pull, when switching targets and when using any actions that don't explicitly cancel autos.")]
    public bool AutoAutos = false;

    [PropertyDisplay("自動下坐騎以使用技能")]
    public bool AutoDismount = true;

    public enum GroundTargetingMode
    {
        [PropertyDisplay("額外點一下手動選點（遊戲原本的行為）")]
        Manual,

        [PropertyDisplay("在目前滑鼠位置施放")]
        AtCursor,

        [PropertyDisplay("在選定目標的位置施放")]
        AtTarget
    }
    [PropertyDisplay("地面指定技能的自動選點")]
    public GroundTargetingMode GTMode = GroundTargetingMode.Manual;

    public bool ActivateAnticheat = true;
}
