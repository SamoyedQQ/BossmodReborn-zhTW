namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DNCConfig : ConfigNode
{
    [PropertyDisplay("讓「前進」對齊鏡頭方向")]
    public bool AlignDashToCamera = false;
}
