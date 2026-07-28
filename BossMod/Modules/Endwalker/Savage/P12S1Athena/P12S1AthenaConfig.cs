namespace BossMod.Endwalker.Savage.P12S1Athena;

[ConfigDisplay(Order = 0x1C1, Parent = typeof(EndwalkerConfig))]
public sealed class P12S1AthenaConfig() : ConfigNode()
{
    public enum EngravementOfSouls1Strategy
    {
        None,

        [PropertyDisplay("輔助職從北開始順時針，找最終位置上第一個相符的人")]
        Default,
    }

    [PropertyDisplay("靈魂雕紋 1：解法提示")]
    public EngravementOfSouls1Strategy Engravement1Hints = EngravementOfSouls1Strategy.Default;
}
