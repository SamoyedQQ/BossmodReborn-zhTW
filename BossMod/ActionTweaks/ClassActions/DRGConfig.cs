namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DRGConfig : ConfigNode
{
    // TODO: generalize to common utility
    public enum ElusiveJumpBehavior : uint
    {
        [PropertyDisplay("遊戲預設（以角色為準，向後）")]
        Default = 0,

        [PropertyDisplay("以角色為準，向前")]
        CharacterForward = 1,

        [PropertyDisplay("以鏡頭為準，向後")]
        CameraBackward = 2,

        [PropertyDisplay("以鏡頭為準，向前")]
        CameraForward = 3,
    }

    [PropertyDisplay("「後跳」方向")]
    public ElusiveJumpBehavior ElusiveJump = ElusiveJumpBehavior.Default;
}
