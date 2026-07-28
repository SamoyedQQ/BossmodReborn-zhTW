namespace BossMod.Endwalker.Ultimate.DSW1;

[ConfigDisplay(Order = 0x200, Parent = typeof(EndwalkerConfig))]
public sealed class DSW1Config() : ConfigNode()
{
    public enum HeavensflameHints
    {
        [PropertyDisplay("不顯示任何提示")]
        None,

        [PropertyDisplay("對應標記顏色：圓＝紅，三角＝綠，十字＝藍，方塊＝紫")]
        Waymarks,

        [PropertyDisplay("LPDU 方位：十字＝南北，方塊＝東北／西南，圓＝東西，三角＝東南／西北")]
        LPDU,
    }

    [PropertyDisplay("天火解法提示")]
    public HeavensflameHints Heavensflame = HeavensflameHints.None;
}
