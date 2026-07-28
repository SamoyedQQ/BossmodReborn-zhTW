namespace BossMod.Endwalker.Savage.P4S2Hesperos;

[ConfigDisplay(Order = 0x142, Parent = typeof(EndwalkerConfig))]
public class P4S2Config() : ConfigNode()
{
    [PropertyDisplay("第 4 幕：帶著暗屬性減益逆時針走 1/8 去踩塔")]
    public bool Act4DarkSoakCCW = false;

    [PropertyDisplay("第 4 幕：逆時針走 3/8 去拉斷水屬性連線")]
    public bool Act4WaterBreakCCW = false;

    [PropertyDisplay("謝幕：由 DD 先拉斷減益")]
    public bool CurtainCallDDFirst = false;
}
