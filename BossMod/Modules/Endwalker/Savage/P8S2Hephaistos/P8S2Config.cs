namespace BossMod.Endwalker.Savage.P8S2;

[ConfigDisplay(Order = 0x182, Parent = typeof(EndwalkerConfig))]
public class P8S2Config() : ConfigNode()
{
    [PropertyDisplay("無盡的荒廢：坦克／治療走右側")]
    public bool LimitlessDesolationTHRight = false;

    [PropertyDisplay("至高概念 1：長減益去南邊的塔")]
    public bool HC1LongGoS = true;
}
