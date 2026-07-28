namespace BossMod.Dawntrail.Savage.M07SBruteAbombinator;

[ConfigDisplay(Order = 0x120, Parent = typeof(DawntrailConfig))]
public sealed class M07SBruteAbombinatorConfig() : ConfigNode()
{
    [PropertyDisplay("啟用種子範圍預測")]
    public bool EnableSeedPrediction = true;

    [PropertyDisplay("啟用臂擊預測")]
    public bool EnableLariatPrediction = true;
}
