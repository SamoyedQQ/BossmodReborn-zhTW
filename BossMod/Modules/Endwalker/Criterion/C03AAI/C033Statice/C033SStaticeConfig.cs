namespace BossMod.Endwalker.VariantCriterion.C03AAI.C033Statice;

[ConfigDisplay(Order = 0x333, Parent = typeof(EndwalkerConfig))]
public class C033SStaticeConfig() : ConfigNode()
{
    [PropertyDisplay("飛鏢 2：補位在相對西側，DD 在相對東側")]
    public bool Fireworks2Invert = false;
}
