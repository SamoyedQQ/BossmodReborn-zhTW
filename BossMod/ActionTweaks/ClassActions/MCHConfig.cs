namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class MCHConfig : ConfigNode
{
    [PropertyDisplay("詠唱「火焰噴射器」時暫停自動循環")]
    public bool PauseForFlamethrower = false;
}
