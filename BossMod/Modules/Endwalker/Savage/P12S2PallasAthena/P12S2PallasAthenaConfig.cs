namespace BossMod.Endwalker.Savage.P12S2PallasAthena;

[ConfigDisplay(Order = 0x1C2, Parent = typeof(EndwalkerConfig))]
public class P12S2PallasAthenaConfig() : ConfigNode()
{
    [PropertyDisplay("泛生論：塔的指派策略")]
    [PropertyCombo("2+0：第一批塔由短連線顏色與 0 個不穩定者踩，之後兩人一起往北踩第二批塔", "2+1：第一批塔由短連線顏色與 1 個不穩定者踩，之後兩人分開踩不同的第二批塔")]
    public bool PangenesisFirstStack = true;
}
