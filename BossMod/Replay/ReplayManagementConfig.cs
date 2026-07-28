namespace BossMod;

public record struct ReplayMemory(string Path, bool IsOpen, DateTime PlaybackPosition);

[ConfigDisplay(Name = "戰鬥錄影", Order = 0)]
public sealed class ReplayManagementConfig : ConfigNode
{
    [PropertyDisplay("顯示錄影管理介面")]
    public bool ShowUI = false;

    [PropertyDisplay("進入或錄製沒有模組的任務時，在聊天視窗提醒")]
    public bool ImportantDutyAlert = true;

    [PropertyDisplay("在任務開始／結束，或野外模組開始／結束時自動錄影")]
    public bool AutoRecord = false;

    [PropertyDisplay("在任務記錄器的重播中自動錄影", tooltip: "Requires auto-record to be turned on")]
    public bool AutoARR = false;

    [PropertyDisplay("保留的錄影數量上限（超過就刪除）")]
    [PropertySlider(0, 1000)]
    public int MaxReplays = 0;

    [PropertyDisplay("在錄影中記錄並保存伺服器封包")]
    public bool RecordServerPackets = false;

    [PropertyDisplay("把伺服器封包寫進 dalamud.log")]
    public bool DumpServerPackets = false;

    [PropertyDisplay("寫入 dalamud.log 時忽略其他玩家的封包")]
    public bool DumpServerPacketsPlayerOnly = false;

    [PropertyDisplay("把用戶端封包寫進 dalamud.log")]
    public bool DumpClientPackets = false;

    [PropertyDisplay("錄製記錄的格式")]
    public ReplayLogFormat WorldLogFormat = ReplayLogFormat.BinaryCompressed;

    [PropertyDisplay("重新載入外掛時開啟先前開著的錄影")]
    public bool RememberReplays;

    [PropertyDisplay("記住先前開啟過的錄影播放位置")]
    public bool RememberReplayTimes;

    // TODO: this should not be part of the actual config! figure out where to store transient user preferences...
    public List<ReplayMemory> ReplayHistory = [];

    public string ReplayFolder = "";
}
