namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class GNBConfig : ConfigNode
{
    [PropertyDisplay("開場前禁止過早使用「閃雷彈」")]
    public bool ForbidEarlyLightningShot = true;
}
