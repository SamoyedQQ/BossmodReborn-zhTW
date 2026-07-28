namespace BossMod.Endwalker.Ultimate.DSW2;

[ConfigDisplay(Order = 0x201, Parent = typeof(EndwalkerConfig))]
public sealed class DSW2Config() : ConfigNode()
{
    [PropertyDisplay("P2 神聖之陣（衝鋒）：分組指派")]
    [GroupDetails(["West/Across", "East/Behind"])]
    [GroupPreset("Default light parties", [0, 1, 0, 1, 0, 1, 0, 1])]
    [GroupPreset("Inverted light parties", [1, 0, 1, 0, 1, 0, 1, 0])]
    public GroupAssignmentLightParties P2SanctityGroups = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 神聖之陣（衝鋒）：分組以暗黑騎士為基準（對面／後方），而非絕對方位（西／東）")]
    public bool P2SanctityRelative = false;

    [PropertyDisplay("P2 神聖之陣（衝鋒）：負責平衡兩組人數的職能（未設定時改與同職能搭檔交換）")]
    public Role P2SanctitySwapRole;

    [PropertyDisplay("P2 神聖之陣（隕石）：必要時自動使用防擊退")]
    public bool P2Sanctity2AutomaticAntiKB = true;

    [PropertyDisplay("P2 神聖之陣（隕石）：配對指派")]
    [GroupDetails(["North", "East", "South", "West"])]
    [GroupPreset("MT/R1 N, OT/R2 S, H1/M1 E, H2/M2 W", [0, 2, 1, 3, 1, 3, 0, 2])]
    [GroupPreset("MT/R1 N, OT/R2 S, H1/M1 W, H2/M2 E", [0, 2, 3, 1, 3, 1, 0, 2])]
    public GroupAssignmentDDSupportPairs P2Sanctity2Pairs = GroupAssignmentDDSupportPairs.DefaultOneMeleePerPair();

    public enum P2PreyCardinals
    {
        [PropertyDisplay("永遠南／北")]
        AlwaysNS,

        [PropertyDisplay("永遠東／西")]
        AlwaysEW,

        [PropertyDisplay("南／北，除非兩個被點名者一開始在東與西")]
        PreferNS,

        [PropertyDisplay("東／西，除非兩個被點名者一開始在北與南")]
        PreferEW,
    }

    [PropertyDisplay("P2 神聖之陣（隕石）：被點名者的偏好正方位")]
    public P2PreyCardinals P2Sanctity2PreyCardinals;

    [PropertyDisplay("P2 神聖之陣（隕石）：即使是 120 度分佈也強制使用偏好正方位（交換較單純，但走位較難）")]
    public bool P2Sanctity2ForcePreferredPrey = true;

    public enum P2PreySwapDirection
    {
        [PropertyDisplay("所有被點名的職能順時針輪轉")]
        RotateCW,

        [PropertyDisplay("所有被點名的職能逆時針輪轉")]
        RotateCCW,

        [PropertyDisplay("配對：北↔東，南↔西")]
        PairsNE,

        [PropertyDisplay("配對：北↔西，南↔東")]
        PairsNW,
    }

    [PropertyDisplay("P2 神聖之陣（隕石）：兩個被點名者都在錯誤正方位時的交換方向")]
    public P2PreySwapDirection P2Sanctity2SwapDirection;

    [PropertyDisplay("P2 神聖之陣（隕石）：被點名職能偏好的外圈塔")]
    [PropertyCombo("逆時針（面朝外時最左邊）", "順時針（面朝外時最右邊）")]
    public bool P2Sanctity2PreferCWTowerAsPrey = true;

    public enum P2OuterTowers
    {
        [PropertyDisplay("不要嘗試指派外圈塔")]
        None,

        [PropertyDisplay("永遠使用偏好方向")]
        AlwaysPreferred,

        [PropertyDisplay("若角度較好，兩位被點名者一律走共同的反方向；沒有被點名者的象限仍使用偏好方向")]
        SynchronizedTargets,

        [PropertyDisplay("若角度較好，兩位被點名者一律走共同的反方向；所有象限的玩家使用相同方向")]
        SynchronizedRole,

        [PropertyDisplay("被點名者走角度最好的方向；沒有被點名者的象限仍使用偏好方向")]
        Individual
    }

    [PropertyDisplay("P2 神聖之陣（隕石）：外圈塔的指派策略")]
    public P2OuterTowers P2Sanctity2OuterTowers = P2OuterTowers.Individual;

    public enum P2InnerTowers
    {
        [PropertyDisplay("不要嘗試指派內圈塔")]
        None,

        [PropertyDisplay("指派最近且不會混淆的內圈塔")]
        Closest,

        [PropertyDisplay("指派順時針方向第一個、且沒有分配給更近玩家的塔")]
        CW,
    }

    [PropertyDisplay("P2 神聖之陣（隕石）：內圈塔的指派策略")]
    public P2InnerTowers P2Sanctity2InnerTowers = P2InnerTowers.CW;

    [PropertyDisplay("P2 神聖之陣（隕石）：非點名職能在第二批塔時使用的斜角")]
    [PropertyCombo("逆時針", "順時針")]
    public bool P2Sanctity2NonPreyTowerCW = false;

    [PropertyDisplay("P3 墮天龍炎：箭頭以西方為準而非東方（因此向前箭頭站東、向後箭頭站西）")]
    public bool P3DiveFromGraceLookWest = false;

    [PropertyDisplay("P3 計數塔：指派")]
    [GroupDetails(["NW Flex", "NE Flex", "SE Flex", "SW Flex", "NW Stay", "NE Stay", "SE Stay", "SW Stay"])]
    [GroupPreset("LPDU", [1, 3, 6, 0, 2, 4, 5, 7])]
    [GroupPreset("LPDU but CCW", [0, 2, 5, 7, 1, 3, 4, 6])]
    [GroupPreset("NA", [1, 3, 4, 6, 0, 2, 5, 7])]
    public GroupAssignmentUnique P3DarkdragonDiveCounterGroups = GroupAssignmentUnique.Default();

    [PropertyDisplay("P3 計數塔：讓位時優先移往逆時針方向的塔（而非順時針）")]
    public bool P3DarkdragonDiveCounterPreferCCWFlex = false;

    public enum P6MortalVow
    {
        [PropertyDisplay("不要假設任何順序")]
        None,

        [PropertyDisplay("LPDU：主坦→副坦→近戰1（近戰2 備援）→遠程1")]
        TanksMeleeR1,

        [PropertyDisplay("LPDU：主坦→副坦→近戰1（近戰2 備援）→遠程2")]
        TanksMeleeR2,
    }

    [PropertyDisplay("P6 必殺之誓：交接順序")]
    public P6MortalVow P6MortalVowOrder = P6MortalVow.None;
}
