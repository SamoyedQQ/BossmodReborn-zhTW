namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class WHMConfig : ConfigNode
{
    [PropertyDisplay("讓「以太步」對齊鏡頭方向")]
    public bool AlignDashToCamera = false;
}
