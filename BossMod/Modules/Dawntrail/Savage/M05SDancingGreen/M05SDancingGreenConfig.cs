namespace BossMod.Dawntrail.Savage.M05SDancingGreen;

[ConfigDisplay(Order = 0x100, Parent = typeof(DawntrailConfig))]
public sealed class M05SDancingGreenConfig() : ConfigNode()
{
    [PropertyDisplay("畫出移動中的連鎖爆炸路徑", tooltip: "If disabled the full Ride the Waves exaflare pattern is drawn from the beginning. Otherwise it will move like in normal mode.")]
    public bool MovingExaflares = true;

    [PropertyDisplay("顯示相同順序的所有聚光燈位置", tooltip: "If enabled all spotlight positions are shown that match your own order.")]
    public bool ShowFromSameOrder = true;
    [PropertyDisplay("顯示不同順序的所有聚光燈位置", tooltip: "If enabled all spotlight positions are shown that do not match your own order.")]
    public bool ShowFromDifferentOrder = false;

    [PropertyDisplay("聚光燈畫出前的剩餘時間")]
    [PropertySlider(0.1f, 34, Speed = 1)]
    public float SpotlightTimer = 34;
}
