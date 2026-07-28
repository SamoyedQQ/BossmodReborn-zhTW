namespace BossMod.Dawntrail.Ultimate.FRU;

[ConfigDisplay(Order = 0x200, Parent = typeof(DawntrailConfig))]
public sealed class FRUConfig() : ConfigNode()
{
    // TODO: fixed tethers option
    [PropertyDisplay("P1 忠誠之縛（4 人連線）：分組指派與調整優先度（數字小的先調整）")]
    [GroupDetails(["N prio 1", "N prio 2", "N prio 3", "N prio 4", "S prio 1", "S prio 2", "S prio 3", "S prio 4"])]
    [GroupPreset("Supports N, DD S", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("G1 N, G2 S, TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P1BoundOfFaithAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P1 忠誠之墮（扇形連線）：繞圈優先度（兩位沒連線且優先度較低的人加入單數組）")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("HRMTTMRH", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P1FallOfFaithAssignment = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P1 忠誠之墮（扇形連線）：單數組往西（而非往北）")]
    public bool P1FallOfFaithEW = false;

    [PropertyDisplay("P1 爆炸：補塔優先度（數字小的去北邊）")]
    [GroupDetails(["Tank N", "Tank S", "Fixed N", "Fixed Center", "Fixed S", "Flex 1", "Flex 2", "Flex 3"])]
    [GroupPreset("H1-R2-H2 fixed, M1-M2-R1 flex", [0, 1, 2, 4, 5, 6, 7, 3])]
    public GroupAssignmentUnique P1ExplosionsAssignment = new() { Assignments = [0, 1, 2, 4, 5, 6, 7, 3] };

    [PropertyDisplay("P1 爆炸：只有當原本的塔是 1 時，調整職能才去補 3/4（而不是繞圈換位）")]
    public bool P1ExplosionsPriorityFill;

    [PropertyDisplay("P1 爆炸：讓坦克重疊吃死刑（有減傷就撐得住，也比較好維持輸出）")]
    public bool P1ExplosionsTankbusterCheese;

    [PropertyDisplay("P2 鑽石星塵：正方位指派")]
    [GroupDetails(["Support N", "Support E", "Support S", "Support W", "DD N", "DD E", "DD S", "DD W"])]
    [GroupPreset("Default", [0, 2, 3, 1, 7, 6, 4, 5])]
    public GroupAssignmentUnique P2DiamondDustCardinals = new() { Assignments = [0, 2, 3, 1, 7, 6, 4, 5] };

    [PropertyDisplay("P2 鑽石星塵：輔助職去逆時針方向的斜角")]
    public bool P2DiamondDustSupportsCCW;

    [PropertyDisplay("P2 鑽石星塵：DD 去逆時針方向的斜角")]
    public bool P2DiamondDustDDCCW;

    [PropertyDisplay("P2 鑽石星塵：擊退分組")]
    [GroupDetails(["G1 (CCW from N)", "G2 (CW from NE)"])]
    public GroupAssignmentLightParties P2DiamondDustKnockbacks = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 光之泛濫：繞圈位置（數字小的靠西，假設順時針輪轉）")]
    [GroupDetails(["N1", "N2", "N3", "N4", "S1", "S2", "S3", "S4"])]
    [GroupPreset("HHTT/RRMM", [2, 3, 0, 1, 6, 7, 4, 5])]
    public GroupAssignmentUnique P2LightRampantAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 究極相對性理論：位置指派（數字小的去西北／西南）")]
    [GroupDetails(["1", "2", "3", "4"])]
    [GroupPreset("HTTH/RMMR", [1, 2, 0, 3, 1, 2, 0, 3])]
    public GroupAssignmentDDSupportPairs P3UltimateRelativityAssignment = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("P3 啟示錄：指派（一隊從北逆時針、二隊從東北順時針，衝突時數字小的先讓位）")]
    [GroupDetails(["G1 prio1", "G1 prio2", "G1 prio3", "G1 prio4", "G2 prio1", "G2 prio2", "G2 prio3", "G2 prio4"])]
    [GroupPreset("TTHH/MMRR", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("TMRH/TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P3ApocalypseAssignments = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 啟示錄：維持輸出的交換（只在優先度 1/2 與 3/4 之間交換，假設分別是近戰與遠程）")]
    public bool P3ApocalypseUptime;

    [PropertyDisplay("P3 啟示錄：忽略交換，散開時使用初始固定位置")]
    public bool P3ApocalypseStaticSpreads;

    [PropertyDisplay("P4 暗輝龍詩：指派（優先度低的偏順時針，優先度最低的輔助職踩北塔）")]
    [GroupDetails(["Support prio1", "Support prio2", "Support prio3", "Support prio4", "DD prio1", "DD prio2", "DD prio3", "DD prio4"])]
    [GroupPreset("Default (healer N)", [2, 3, 0, 1, 4, 5, 6, 7])]
    public GroupAssignmentUnique P4DarklitDragonsongAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P4 時間結晶：爪子的指派（優先度低的往西）", separator: true)]
    [GroupDetails(["Prio 1", "Prio 2", "Prio 3", "Prio 4", "Prio 5", "Prio 6", "Prio 7", "Prio 8"])]
    [GroupPreset("Default HTMR", [3, 2, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P4CrystallizeTimeAssignments = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    // ai-only settings
    [PropertyDisplay("P1 旋風破（分散扇形）：引導鐘面位置（輔助職應靠近 DD 以便處理兩人分擔）", tooltip: "Only used by AI")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("Default", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique P1CyclonicBreakSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P1 旋風破（分散扇形）：兩人組的閃避方向", tooltip: "Only used by AI")]
    [PropertyCombo("輔助職順時針，DD 逆時針", "輔助職逆時針，DD 順時針")]
    public bool P1CyclonicBreakStackSupportsCCW = true;

    [PropertyDisplay("P1 旋風破（分散扇形）：輔助職的散開閃避方向", tooltip: "Only used by AI")]
    [PropertyCombo("順時針", "逆時針")]
    public bool P1CyclonicBreakSpreadSupportsCCW;

    [PropertyDisplay("P1 旋風破（分散扇形）：DD 的散開閃避方向", tooltip: "Only used by AI")]
    [PropertyCombo("順時針", "逆時針")]
    public bool P1CyclonicBreakSpreadDDCCW;

    [PropertyDisplay("P1 理想天空：初始鐘面位置（主坦應靠近副坦以便處理死刑）", tooltip: "Only used by AI")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("Default", [0, 1, 6, 2, 5, 3, 7, 4])]
    public GroupAssignmentUnique P1UtopianSkyInitialSpots = new() { Assignments = [0, 1, 6, 2, 5, 3, 7, 4] };

    [PropertyDisplay("P1 理想天空：散開位置（一隊從北逆時針、二隊從東北順時針）", tooltip: "Only used by AI")]
    [GroupDetails(["G1 Close", "G1 Far Center", "G1 Far Left", "G1 Far Right", "G2 Close", "G2 Far Center", "G2 Far Left", "G2 Far Right"])]
    [GroupPreset("Default", [1, 5, 0, 4, 2, 6, 3, 7])]
    public GroupAssignmentUnique P1UtopianSkySpreadSpots = new() { Assignments = [1, 5, 0, 4, 2, 6, 3, 7] };

    [PropertyDisplay("P2 鏡中鏡：第一次分散扇形的散開位置（從王看向藍鏡）", tooltip: "Only used by AI")]
    [GroupDetails(["Boss opposite right", "Boss opposite left", "Boss side right", "Boss side left", "Mirror diagonal right", "Mirror diagonal left", "Mirror wall right", "Mirror wall left"])]
    [GroupPreset("Default", [0, 1, 4, 5, 2, 3, 6, 7])]
    public GroupAssignmentUnique P2MirrorMirror1SpreadSpots = new() { Assignments = [0, 1, 4, 5, 2, 3, 6, 7] };

    [PropertyDisplay("P2 鏡中鏡：第二次分散扇形的散開位置（面向紅鏡；若兩面紅鏡對稱則假設順時針輪轉）", tooltip: "Only used by AI")]
    [GroupDetails(["Boss wall opposite other", "Boss wall facing other", "Boss center", "Boss diagonal", "Mirror wall right", "Mirror wall left", "Mirror center right", "Mirror center left"])]
    [GroupPreset("Default", [1, 0, 6, 7, 2, 3, 4, 5])]
    public GroupAssignmentUnique P2MirrorMirror2SpreadSpots = new() { Assignments = [1, 0, 6, 7, 2, 3, 4, 5] };

    [PropertyDisplay("P2 光之泛濫後的放逐：散開鐘面位置（輔助職應靠近 DD 以便處理分擔）", tooltip: "Only used by AI")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("Default", [0, 4, 6, 2, 5, 3, 7, 1])]
    public GroupAssignmentUnique P2Banish2SpreadSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P2 光之泛濫後的放逐：由哪個職能離開預設散開點來處理分擔", tooltip: "Only used by AI")]
    [PropertyCombo("DD", "輔助職")]
    public bool P2Banish2SupportsMoveToStack = true;

    [PropertyDisplay("P2 光之泛濫後的放逐：處理兩人分擔時的移動方向", tooltip: "Only used by AI")]
    [PropertyCombo("順時針", "逆時針")]
    public bool P2Banish2MoveCCWToStack = true;

    [PropertyDisplay("P2 中場：鐘面位置（正方位優先處理各自的水晶，斜角負責引導）", tooltip: "Only used by AI")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("Default", [0, 2, 5, 3, 4, 6, 7, 1])]
    public GroupAssignmentUnique P2IntermissionClockSpots = new() { Assignments = [0, 2, 5, 3, 4, 6, 7, 1] };

    [PropertyDisplay("P3 啟示錄：一隊的暗之水 1 方向（二隊為相反）", tooltip: "Only used by AI")]
    [PropertySlider(-180, 180)]
    public float P3ApocalypseDarkWater1ReferenceDirection = -90;

    [PropertyDisplay("P3 暗夜之舞：引導者", tooltip: "Only used by AI")]
    [PropertyCombo("主坦", "副坦")]
    public bool P3DarkestDanceOTBait;

    [PropertyDisplay("P4 幽暗之舞：引導者", tooltip: "Only used by AI")]
    [PropertyCombo("主坦", "副坦")]
    public bool P4SomberDanceOTBait = true;

    [PropertyDisplay("P5 死亡輪迴：左右指派", tooltip: "Only used by AI")]
    [GroupDetails(["Left (looking at boss)", "Right (looking at boss)"])]
    public GroupAssignmentLightParties P5AkhMornAssignments = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P5 兩極打擊：引導順序", tooltip: "Only used by AI")]
    [GroupDetails(["Left 1", "Left 2", "Left 3", "Left 4", "Right 1", "Right 2", "Right 3", "Right 4"])]
    [GroupPreset("TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P5PolarizingStrikesAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };
}
