namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class RPRConfig : ConfigNode
{
    [PropertyDisplay("開場前禁止過早使用「勾鐮」")]
    public bool ForbidEarlyHarpe = true;

    [PropertyDisplay("讓「地獄退去／襲來」對齊鏡頭方向")]
    public bool AlignDashToCamera = false;
}
