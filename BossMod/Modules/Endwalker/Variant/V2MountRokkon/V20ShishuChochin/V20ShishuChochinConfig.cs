namespace BossMod.Endwalker.VariantCriterion.V2MountRokkon.V20ShishuChochin;

[ConfigDisplay(Order = 0x100, Parent = typeof(EndwalkerConfig))]
public sealed class V20ShishuChochinConfig() : ConfigNode()
{
    [PropertyDisplay("啟用第 12 條路線的燈籠 AI")]
    public bool P12LanternAI = false;
}
