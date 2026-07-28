namespace BossMod.Dawntrail.Extreme.Ex6GuardianArkveld;

[ConfigDisplay(Order = 0x150, Parent = typeof(DawntrailConfig))]
public class Ex6GuardianArkveldConfig : ConfigNode
{
    public enum LimitCutStrategy
    {
        [PropertyDisplay("在正方位輪流（1 西／東）")]
        Circle,
        [PropertyDisplay("偶數往北，奇數往南")]
        EvenNorth,
    }

    [PropertyDisplay("限制解除的站位提示")]
    public LimitCutStrategy LimitCutHints = LimitCutStrategy.Circle;
}
