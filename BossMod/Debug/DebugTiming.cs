using Dalamud.Bindings.ImGui;

namespace BossMod;

public sealed class DebugTiming
{
    uint _prevFrameCounter;
    long _prevQPC;

    public unsafe void Draw()
    {
        var fwk = FFXIVClientStructs.FFXIV.Client.System.Framework.Framework.Instance();
        var dtReal = (double)(fwk->PerformanceCounterValue - _prevQPC) / fwk->PerformanceCounterFrequency;
        ImGui.TextUnformatted($"影格計數：{fwk->FrameCounter}");
        ImGui.TextUnformatted($"實際影格時間：{fwk->FrameDeltaTime}");
        ImGui.TextUnformatted($"影格率：{fwk->FrameRate}");
        ImGui.TextUnformatted($"強制影格時間：{fwk->FrameDeltaTimeOverride}");
        ImGui.TextUnformatted($"強制下一影格時間：{fwk->NextFrameDeltaTimeOverride}");
        ImGui.TextUnformatted($"影格時間倍率：{fwk->FrameDeltaFactor}");
        ImGui.TextUnformatted($"遊戲速度倍率：{fwk->GameSpeedMultiplier}");
        ImGui.TextUnformatted($"高精度計時器頻率：{fwk->PerformanceCounterFrequency}");
        ImGui.TextUnformatted($"高精度計時器數值：{fwk->PerformanceCounterValue}");
        ImGui.TextUnformatted($"原始影格時間：{fwk->RealFrameDeltaTime}");
        ImGui.TextUnformatted($"實際影格時間：{dtReal} = 原始 + {dtReal - fwk->RealFrameDeltaTime}");
        ImGui.TextUnformatted($"影格時間毫秒精度：{fwk->FrameDeltaTimeMSInt} + {fwk->FrameDeltaTimeMSRem}");
        ImGui.TextUnformatted($"影格時間微秒精度：{fwk->FrameDeltaTimeUSInt} + {fwk->FrameDeltaTimeUSRem}");
        ImGui.TextUnformatted($"計時器時間：{DateTime.UnixEpoch.AddSeconds(fwk->UtcTime.Timestamp)}");
        _prevFrameCounter = fwk->FrameCounter;
        _prevQPC = fwk->PerformanceCounterValue;
    }
}
