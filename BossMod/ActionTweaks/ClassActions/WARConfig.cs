namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class WARConfig : ConfigNode
{
    [PropertyDisplay("「原初的解放」優先以自己為目標；需啟用智慧選取（並可用滑鼠停留覆蓋目標）")]
    public bool HolmgangSelf = true;

    [PropertyDisplay("開場前禁止過早使用「投擲戰斧」")]
    public bool ForbidEarlyTomahawk = true;
}
