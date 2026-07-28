namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PCTConfig : ConfigNode
{
    [PropertyDisplay("讓「速涂」對齊鏡頭方向")]
    public bool AlignDashToCamera = false;
}
