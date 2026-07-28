namespace BossMod.Endwalker.Ultimate.TOP;

[ConfigDisplay(Order = 0x210, Parent = typeof(EndwalkerConfig))]
public sealed class TOPConfig() : ConfigNode()
{
    [PropertyDisplay("P1 程式迴圈：指派（一隊從西北順時針、二隊預設逆時針，衝突時數字小的先讓位）")]
    [GroupDetails(["G1 prio1", "G1 prio2", "G1 prio3", "G1 prio4", "G2 prio1", "G2 prio2", "G2 prio3", "G2 prio4"])]
    [GroupPreset("LPDU (global): M1>M2>MT>OT>R1>R2>H1>H2", [5, 4, 1, 0, 7, 6, 3, 2])]
    [GroupPreset("NA (snake prio): TMRH, group 2 north", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1ProgramLoopAssignments = new() { Assignments = [5, 4, 1, 0, 7, 6, 3, 2] };

    [PropertyDisplay("P1 程式迴圈：改用全域優先度－把一隊視為編號小於二隊（因此一隊較可能讓位）")]
    public bool P1ProgramLoopGlobalPriority = true;

    [PropertyDisplay("P1 全能之神：指派（一隊北、二隊南，預設順時針調整，衝突時數字小的先讓位）")]
    [GroupDetails(["G1 prio1", "G1 prio2", "G1 prio3", "G1 prio4", "G2 prio1", "G2 prio2", "G2 prio3", "G2 prio4"])]
    [GroupPreset("LPDU (light parties): flex T>M>R", [0, 4, 3, 7, 1, 5, 2, 6])]
    [GroupPreset("NA (snake prio): TMRH, group 2 north", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1PantokratorAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };

    [PropertyDisplay("P1 全能之神：分組位置")]
    [PropertyCombo("南／北", "東北／西南")]
    public bool P1PantokratorNESW = false;

    [PropertyDisplay("P1 全能之神：改用全域優先度－把一隊視為編號小於二隊（因此一隊較可能讓位）")]
    public bool P1PantokratorGlobalPriority = false;

    [PropertyDisplay("P2 隊伍協同：指派（面向眼睛時一隊左、二隊右，衝突時數字小的先讓位）")]
    [GroupDetails(["G1 prio1", "G1 prio2", "G1 prio3", "G1 prio4", "G2 prio1", "G2 prio2", "G2 prio3", "G2 prio4"])]
    [GroupPreset("LPDU (light parties): flex R>M>H", [3, 7, 2, 6, 1, 5, 0, 4])]
    [GroupPreset("NA (HRMT conga)", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P2PartySynergyAssignments = new() { Assignments = [3, 7, 2, 6, 1, 5, 0, 4] };

    [PropertyDisplay("P2 隊伍協同：改用全域優先度－把一隊視為編號小於二隊（因此一隊較可能讓位）")]
    public bool P2PartySynergyGlobalPriority = false;

    [PropertyDisplay("P2 隊伍協同：遠端故障（遠連線）的二隊順序")]
    [PropertyCombo("GPOB（只交換 B 與 G）（北美）", "GOPB（反向順序）（LPDU）")]
    public bool P2PartySynergyG2ReverseAll = true;

    [PropertyDisplay("P2 隊伍協同：兩個集合都在同一組時的交換優先度")]
    [PropertyCombo("最北邊的一對（北美）", "最南邊的一對（LPDU）")]
    public bool P2PartySynergyStackSwapSouth = true;

    [PropertyDisplay("P3 中場：散開／集合位置指派，由西到東")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (RMTH HTMR)", [2, 5, 3, 4, 1, 6, 0, 7])]
    [GroupPreset("NA (HRMT conga)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3IntermissionAssignments = new() { Assignments = [2, 5, 3, 4, 1, 6, 0, 7] };

    [PropertyDisplay("P3 中場：散開／集合位置")]
    [PropertyCombo("集合在南，散開在北", "集合在北，散開在南")]
    public bool P3IntermissionStacksNorth = true;

    [PropertyDisplay("P3 監視者：優先度，由北到南")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (HTMR)", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("NA (HRMT conga)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3MonitorsAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P3 監視者：安全側監視者的位置")]
    [PropertyCombo("北（LPDU）", "南（Aether）")]
    public bool P3LastMonitorSouth = false;

    [PropertyDisplay("P4 波動砲：優先度，由北到南（假設由南方讓位）")]
    [GroupDetails(["W1", "E1", "W2", "E2", "W3", "E3", "W4", "E4"])]
    [GroupPreset("LPDU (TRHM)", [0, 1, 4, 5, 6, 7, 2, 3])]
    public GroupAssignmentUnique P4WaveCannonAssignments = new() { Assignments = [0, 1, 4, 5, 6, 7, 2, 3] };
}
