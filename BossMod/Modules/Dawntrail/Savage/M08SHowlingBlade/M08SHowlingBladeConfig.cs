namespace BossMod.Dawntrail.Savage.M08SHowlingBlade;

[ConfigDisplay(Order = 0x130, Parent = typeof(DawntrailConfig))]
public sealed class M08SHowlingBladeConfig() : ConfigNode()
{
    [PropertyDisplay("顯示平台編號")]
    public bool ShowPlatformNumbers = true;

    [PropertyDisplay("平台編號顏色：")]
    public Color[] PlatformNumberColors = [new(0xffffffff), new(0xffffffff), new(0xffffffff), new(0xffffffff), new(0xffffffff)];

    [PropertyDisplay("平台編號文字大小")]
    [PropertySlider(0.1f, 100, Speed = 1)]
    public float PlatformNumberFontSize = 22;

    public enum ReignStrategy
    {
        [PropertyDisplay("顯示目前職能的兩個安全點")]
        Any,
        [PropertyDisplay("假設從場地中央看向王時，一隊在左、二隊在右")]
        Standard,
        [PropertyDisplay("假設從場地中央看向王時，一隊在右、二隊在左")]
        Inverse,
        [PropertyDisplay("無")]
        Disabled
    }

    [PropertyDisplay("革命／卓越統治的站位提示")]
    public ReignStrategy ReignHints = ReignStrategy.Standard;

    [PropertyDisplay("在「孤狼悲歌」顯示 Rinon／毒友的塔位")]
    public bool LoneWolfsLamentHints = true;
}
