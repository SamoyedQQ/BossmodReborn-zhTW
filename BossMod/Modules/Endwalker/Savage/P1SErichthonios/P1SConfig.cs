namespace BossMod.Endwalker.Savage.P1SErichthonios;

[ConfigDisplay(Order = 0x110, Parent = typeof(EndwalkerConfig))]
public class P1SConfig() : ConfigNode()
{
    public enum Corner { NW, NE, SE, SW }

    [PropertyDisplay("不節制：非對稱模式下與北方交換的角落")]
    public Corner IntemperanceAsymmetricalSwapCorner = Corner.NW;
}
