namespace BossMod.Dawntrail.Extreme.Ex3QueenEternal;

[ConfigDisplay(Order = 0x010, Parent = typeof(DawntrailConfig))]
sealed class Ex3QueenEternalConfig() : ConfigNode()
{
    [PropertyDisplay("絕對權威：無視核爆，集合在一起")]
    public bool AbsoluteAuthorityIgnoreFlares = true;

    [PropertyDisplay("西／東連線的固定橋位", tooltip: "West/East stretch tethers without crossing is typically used on EU/NA partyfinder, the other option is usually used by JP")]
    [PropertyCombo("不交叉", "十字（日式）")]
    public bool SideTethersCrossStrategy = false;
}
