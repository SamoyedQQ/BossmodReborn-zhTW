namespace BossMod.Shadowbringers.Ultimate.TEA;

[SkipLocalsInit]
[ConfigDisplay(Order = 0x200, Parent = typeof(ShadowbringersConfig))]
public sealed class TEAConfig() : ConfigNode()
{
    public enum P2Intermission
    {
        [PropertyDisplay("不顯示任何提示")]
        None,

        [PropertyDisplay("永遠顯示 西→東北 的提示")]
        AlwaysFirst,

        [PropertyDisplay("1/2/5/6 走 西→東北，3/4/7/8 走 東→西南")]
        FirstForOddPairs,
    }

    [PropertyDisplay("中場：安全點提示")]
    public P2Intermission P2IntermissionHints = P2Intermission.FirstForOddPairs;

    [PropertyDisplay("P2：nisi 配對指派")]
    [GroupDetails(["Pair 1", "Pair 2", "Pair 3", "Pair 4"])]
    [GroupPreset("Melee together", [0, 1, 2, 3, 0, 1, 2, 3])]
    [GroupPreset("DD CCW", [0, 2, 1, 3, 1, 0, 2, 3])]
    public GroupAssignmentDDSupportPairs P2NisiPairs = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();
}
