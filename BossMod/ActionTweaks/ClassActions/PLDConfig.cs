namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PLDConfig : ConfigNode
{
    [PropertyDisplay("開場前禁止過早使用「神聖之陣」")]
    public bool ForbidEarlyHolySpirit = true;

    [PropertyDisplay("開場前禁止過早使用「投盾」（尚未解鎖「神聖之陣」時）")]
    public bool ForbidEarlyShieldLob = true;

    public enum WingsBehavior : uint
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

    [PropertyDisplay("「武裝戍衛」方向")]
    public WingsBehavior Wings = WingsBehavior.Default;
}
