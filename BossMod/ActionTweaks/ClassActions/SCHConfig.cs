namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class SCHConfig : ConfigNode
{
    [PropertyDisplay("開場前禁止過早使用「悶熱」")]
    public bool ForbidEarlyBroil = true;
}
