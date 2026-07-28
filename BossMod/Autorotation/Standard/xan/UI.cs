using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.Autorotation.xan;

public class TargetingRenderer : TrackRenderer
{
    public override void DrawLabel(StrategyConfig config)
    {
        ImGui.Text("選取目標");
        ImGui.SameLine();
        UIMisc.HelpMarker("這些設定只影響循環模組要把技能打在誰身上。不論你選哪一個，此模組都不會改變你在遊戲中實際選取的目標（hard target）。\n\n若想讓模組自動切換實際目標，請使用「AI」→「自動選取目標」。");
    }

    public override bool DrawValue(StrategyConfigTrack config, ref StrategyValueTrack value)
    {
        var ix = value.Option;
        var modified = false;
        var opt = (Targeting)ix;

        var forcepri = opt == Targeting.AutoPrimary;
        var trypri = forcepri || opt == Targeting.AutoTryPri;

        if (ImGui.RadioButton("使用玩家的目標", opt == Targeting.Manual))
        {
            value.Option = 0;
            modified = true;
        }
        if (ImGui.RadioButton("自動挑選最佳目標", opt != Targeting.Manual))
        {
            if (opt != Targeting.Auto)
            {
                value.Option = 1;
                modified = true;
            }
        }
        using (ImRaii.Disabled(opt == Targeting.Manual))
        {
            ImGui.Indent();
            if (ImGui.Checkbox("確保打得到玩家的目標", ref trypri))
            {
                value.Option = trypri ? 3 : 1;
                modified = true;
            }
            using (ImRaii.Disabled(!trypri))
            {
                if (ImGui.Checkbox("玩家沒有目標時不做任何事", ref forcepri))
                {
                    value.Option = forcepri ? 2 : 3;
                    modified = true;
                }
            }
            ImGui.Unindent();
        }

        return modified;
    }
}

public class OffensiveStrategyRenderer : TrackRenderer
{
    private static readonly List<string> optionNames = ["Automatic", "Disabled", "Forced"];

    public override bool DrawValue(StrategyConfigTrack config, ref StrategyValueTrack value) => UICombo.Radio(typeof(OffensiveStrategy), ref value.Option, true, i => optionNames.BoundSafeAt(i, "")!);
}

public class DefaultOnRenderer : TrackRenderer
{
    public override bool DrawValue(StrategyConfigTrack config, ref StrategyValueTrack value)
    {
        var enabled = value.Option == 0;

        if (ImGui.Checkbox("已啟用", ref enabled))
        {
            value.Option = enabled ? 0 : 1;
            return true;
        }

        return false;
    }
}

public class DefaultOffRenderer : TrackRenderer
{
    public override bool DrawValue(StrategyConfigTrack config, ref StrategyValueTrack value)
    {
        var enabled = value.Option == 1;

        if (ImGui.Checkbox("已啟用", ref enabled))
        {
            value.Option = enabled ? 1 : 0;
            return true;
        }

        return false;
    }
}
