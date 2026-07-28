namespace BossMod.Autorotation;

[ConfigDisplay(Name = "自動循環", Order = 5)]
public sealed class AutorotationConfig : ConfigNode
{
    [PropertyDisplay("顯示遊戲內介面")]
    public bool ShowUI = false;

    public enum DtrStatus
    {
        [PropertyDisplay("已停用")]
        None,
        [PropertyDisplay("僅文字")]
        TextOnly,
        [PropertyDisplay("含圖示")]
        Icon
    }

    [PropertyDisplay("在伺服器資訊列顯示自動循環的預設組合")]
    public DtrStatus ShowDTR = DtrStatus.None;

    [PropertyDisplay("隱藏 VBM 預設組合", tooltip: "If you've created your own presets and no longer need the included default, this option will prevent it from being shown in the Autorotation and Preset Editor windows.")]
    public bool HideDefaultPreset = false;

    public bool SuggestHealerAI = true;

    [PropertyDisplay("在遊戲世界中顯示站位提示", tooltip: "Show tips for positional abilities, indicating to move to the flank or rear of your target")]
    public bool ShowPositionals = false;

    [PropertyDisplay("死亡時自動停用自動循環")]
    public bool ClearPresetOnDeath = true;

    [PropertyDisplay("脫離戰鬥時自動停用自動循環")]
    public bool ClearPresetOnCombatEnd = false;

    [PropertyDisplay("觸發誘敵陷阱時自動停用自動循環", tooltip: "Only applicable in Deep Dungeons")]
    public bool ClearPresetOnLuring = false;

    [PropertyDisplay("脫離戰鬥時自動重新啟用被強制停用的自動循環")]
    public bool ClearForceDisableOnCombatEnd = true;

    [PropertyDisplay("提前開場門檻", tooltip: "If someone enters combat with a boss when the countdown is longer than this value, it's consider a ninja-pull and autorotation is force disabled")]
    [PropertySlider(0, 30, Speed = 1)]
    public float EarlyPullThreshold = 1.5f;
}
