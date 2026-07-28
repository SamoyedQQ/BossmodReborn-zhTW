using Dalamud.Game.Gui;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Dalamud.Bindings.ImGui;

namespace BossMod;

sealed unsafe class DebugAction : IDisposable
{
    private int _customAction;
    private readonly UITree _tree = new();
    private readonly WorldState _ws;
    private readonly ActionManagerEx _amex;

    private bool _autoAttack;
    //private delegate byte SetAutoAttackDelegate(byte* self, byte value, byte sendPacket, byte isInstant);
    //private readonly HookAddress<SetAutoAttackDelegate> _hook;

    public DebugAction(WorldState ws, ActionManagerEx amex)
    {
        _ws = ws;
        _amex = amex;
        //_hook = new(Service.SigScanner.Module.BaseAddress + 0xAD3740, SetAutoAttackDetour);
        Service.Log("---");
    }

    public void Dispose()
    {
        //_hook.Dispose();
    }

    public void DrawActionManagerExtensions()
    {
        var pc = FFXIVClientStructs.FFXIV.Client.Game.Object.GameObjectManager.Instance()->Objects.IndexSorted[0].Value;
        var pcCast = pc != null ? ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)pc)->GetCastInfo() : null;
        var amr = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
        var aidCastAction = _amex.CastAction;
        var aidCastSpell = _amex.CastSpell;
        var aidCombo = new ActionID(ActionType.Spell, amr->Combo.Action);
        var aidQueued = _amex.QueuedAction;
        var aidGTAction = new ActionID((ActionType)amr->AreaTargetingActionType, amr->AreaTargetingActionId);
        var aidGTSpell = new ActionID(ActionType.Spell, amr->AreaTargetingSpellId);
        ImGui.TextUnformatted($"ActionManager 單例位址：0x{(ulong)amr:X}");
        ImGui.TextUnformatted($"動作鎖：{amr->AnimationLock:f3}");
        ImGui.TextUnformatted($"詠唱：{aidCastAction} / {aidCastSpell}，進度={amr->CastTimeElapsed:f3}/{amr->CastTimeTotal:f3}，目標={amr->CastTargetId:X}/{Utils.Vec3String(amr->CastTargetPosition)}");
        if (pcCast != null)
            ImGui.TextUnformatted($"詠唱（物件）：{pcCast->IsCasting} {new ActionID((ActionType)pcCast->ActionType, pcCast->ActionId)}，進度={pcCast->CurrentCastTime:f3}/{pcCast->BaseCastTime:f3}/{pcCast->TotalCastTime:f3}");
        ImGui.TextUnformatted($"連段：{aidCombo}，{_amex.ComboTimeLeft:f3}");
        ImGui.TextUnformatted($"佇列：{(amr->ActionQueued ? "active" : "inactive")}，{aidQueued} @ {(ulong)amr->QueuedTargetId:X} [{amr->QueueType}]，連段={amr->QueuedComboRouteId}");
        ImGui.TextUnformatted($"地面指定：{aidGTAction} / {aidGTSpell}，參數={Utils.ReadField<uint>(amr, 0x94)}，目標={amr->AreaTargetingExecuteAtObject:X}/{amr->AreaTargetingExecuteAtCursor}，a0={Utils.ReadField<byte>(amr, 0xA0):X2}，bc={Utils.ReadField<byte>(amr, 0xBC):X}");
        ImGui.TextUnformatted($"弩砲：{amr->BallistaActive} {amr->BallistaRowId} @ {amr->BallistaOrigin} 角度={amr->BallistaRefAngle.Radians()} 半徑={amr->BallistaRadius} 目標={amr->BallistaEntityId:X8}");
        ImGui.TextUnformatted($"上次使用的技能序號：{amr->LastUsedActionSequence}");
        //ImGui.TextUnformatted($"GT config: 298={Framework.Instance()->SystemConfig.GetConfigOption(298)->Value.UInt}");
        if (ImGui.Button("地面指定完成"))
        {
            amr->AreaTargetingExecuteAtCursor = true;
        }
        ImGui.SameLine();
        if (ImGui.Button("地面指定設定目標"))
        {
            var target = TargetSystem.Instance()->Target;
            amr->AreaTargetingExecuteAtObject = target != null ? target->GetGameObjectId() : 0xE0000000;
        }

        if (ImGui.Button("逆時針旋轉 30 度"))
        {
            _amex.FaceDirection((_ws.Party.Player()?.Rotation ?? 0.Degrees()) + 30.Degrees());
        }
    }

    public void DrawActionData()
    {
        var mgr = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
        ImGui.InputInt("要顯示詳細資訊的技能", ref _customAction);
        if (_customAction != 0)
        {
            var data = Service.LuminaRow<Lumina.Excel.Sheets.Action>((uint)_customAction);
            if (data != null)
            {
                ImGui.TextUnformatted($"名稱：{data.Value.Name}");
                ImGui.TextUnformatted($"詠唱時間：{data.Value.Cast100ms * 0.1f:f1} + {data.Value.ExtraCastTime100ms * 0.1f:f1}");
                ImGui.TextUnformatted($"距離：{data.Value.Range}");
                ImGui.TextUnformatted($"效果範圍：{data.Value.EffectRange}");
                ImGui.TextUnformatted($"冷卻群組：{data.Value.CooldownGroup}");
                ImGui.TextUnformatted($"最大充能：{data.Value.MaxCharges}");
                ImGui.TextUnformatted($"分類：{data.Value.ActionCategory.RowId}（{data.Value.ActionCategory.ValueNullable?.Name}）");

                if (data.Value.CooldownGroup > 0 && data.Value.CooldownGroup <= mgr->Cooldowns.Length)
                {
                    ref var cd = ref mgr->Cooldowns[data.Value.CooldownGroup - 1];
                    ImGui.TextUnformatted($"冷卻：進行中={cd.IsActive}，{cd.Elapsed:f3}/{cd.Total:f3}");
                }
            }
        }

        var hover = Service.GameGui.HoveredAction;
        if (hover.ActionID != 0)
        {
            var mnemonic = Service.ClientState.LocalPlayer?.ClassJob.ValueNullable?.Abbreviation.ToString();
            var rotationType = mnemonic != null ? Type.GetType($"BossMod.{mnemonic}Rotation")?.GetNestedType("AID") : null;
            ImGui.TextUnformatted($"滑鼠停留的技能：{hover.ActionKind} {hover.ActionID}（基礎={hover.BaseActionID}）（{mnemonic}：{rotationType?.GetEnumName(hover.ActionID)}）");

            string name = "";
            var type = FFXIVClientStructs.FFXIV.Client.Game.ActionType.None;
            uint unlockLink = 0;
            if ((int)hover.ActionKind == 24) // action
            {
                var data = Service.LuminaRow<Lumina.Excel.Sheets.Action>(hover.ActionID);
                name = data?.Name.ToString() ?? "";
                type = FFXIVClientStructs.FFXIV.Client.Game.ActionType.Action;
                unlockLink = data?.UnlockLink.RowId ?? 0;
            }
            else if (hover.ActionKind == HoverActionKind.GeneralAction)
            {
                var data = Service.LuminaRow<Lumina.Excel.Sheets.GeneralAction>(hover.ActionID);
                name = data?.Name.ToString() ?? "";
                type = FFXIVClientStructs.FFXIV.Client.Game.ActionType.GeneralAction;
                unlockLink = data?.UnlockLink ?? 0;
            }
            else if (hover.ActionKind == HoverActionKind.Trait)
            {
                var data = Service.LuminaRow<Lumina.Excel.Sheets.Trait>(hover.ActionID);
                name = data?.Name.ToString() ?? "";
                unlockLink = data?.Quest.RowId ?? 0;
            }

            ImGui.TextUnformatted($"名稱：{name}");
            ImGui.TextUnformatted($"解鎖條件：{unlockLink}（{Service.LuminaRow<Lumina.Excel.Sheets.Quest>(unlockLink)?.Name}）= {FFXIVClientStructs.FFXIV.Client.Game.QuestManager.IsQuestComplete(unlockLink)}");
            if (hover.ActionKind == HoverActionKind.Action)
            {
                ImGui.TextUnformatted($"距離：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetActionRange(hover.ActionID)}");
                ImGui.TextUnformatted($"充能數：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetMaxCharges(hover.ActionID, 0)}");
                ImGui.TextUnformatted($"調整後 ID：{mgr->GetAdjustedActionId(hover.ActionID)}");
            }

            if (type != FFXIVClientStructs.FFXIV.Client.Game.ActionType.None)
            {
                //ImGui.TextUnformatted($"Cost: {FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetActionCost(type, hover.ActionID, 0, 0, 0, 0)}");
                var action = new ActionID((ActionType)type, hover.ActionID);
                DrawStatus("Status RC", action, true, true);
                DrawStatus("Status R-", action, true, false);
                DrawStatus("Status -C", action, false, true);
                DrawStatus("Status --", action, false, false);
                ImGui.TextUnformatted($"調整後冷卻：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetAdjustedRecastTime(type, hover.ActionID):f2}");
                ImGui.TextUnformatted($"調整後詠唱：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetAdjustedCastTime(type, hover.ActionID):f2}");
                ImGui.TextUnformatted($"冷卻時間：{mgr->GetRecastTime(type, hover.ActionID):f2}");
                ImGui.TextUnformatted($"冷卻已過：{mgr->GetRecastTimeElapsed(type, hover.ActionID):f2}");
                ImGui.TextUnformatted($"冷卻計時進行中：{mgr->IsRecastTimerActive(type, hover.ActionID)}");
                var groupID = mgr->GetRecastGroup((int)type, hover.ActionID);
                ImGui.TextUnformatted($"冷卻群組：{groupID}");
                var group = mgr->GetRecastGroupDetail(groupID);
                if (group != null)
                    ImGui.TextUnformatted($"冷卻群組詳情：進行中={group->IsActive}，技能={group->ActionId}，已過={group->Elapsed:f3}，總計={group->Total:f3}，剩餘冷卻={group->Total - group->Elapsed:f3}");
            }
        }
        else if (Service.GameGui.HoveredItem != 0)
        {
            var itemID = (uint)Service.GameGui.HoveredItem % 1000000;
            var isHQ = Service.GameGui.HoveredItem / 1000000 > 0;
            ImGui.TextUnformatted($"滑鼠停留的道具：{Service.GameGui.HoveredItem}");
            ImGui.TextUnformatted($"名稱：{Service.LuminaRow<Lumina.Excel.Sheets.Item>(itemID)?.Name}{(isHQ ? " (HQ)" : "")}");
            ImGui.TextUnformatted($"數量：{FFXIVClientStructs.FFXIV.Client.Game.InventoryManager.Instance()->GetInventoryItemCount(itemID, isHQ, false, false)}");
            ImGui.TextUnformatted($"狀態：{mgr->GetActionStatus(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID)}");
            ImGui.TextUnformatted($"調整後冷卻：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetAdjustedRecastTime(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID):f2}");
            ImGui.TextUnformatted($"調整後詠唱：{FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetAdjustedCastTime(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID):f2}");
            ImGui.TextUnformatted($"冷卻時間：{mgr->GetRecastTime(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID):f2}");
            ImGui.TextUnformatted($"冷卻已過：{mgr->GetRecastTimeElapsed(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID):f2}");
            ImGui.TextUnformatted($"冷卻計時進行中：{mgr->IsRecastTimerActive(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Item, itemID)}");
            var groupID = mgr->GetRecastGroup(2, itemID);
            ImGui.TextUnformatted($"冷卻群組：{groupID}");
            var group = mgr->GetRecastGroupDetail(groupID);
            if (group != null)
                ImGui.TextUnformatted($"冷卻群組詳情：進行中={group->IsActive}，技能={group->ActionId}，已過={group->Elapsed}，總計={group->Total}");
        }
        else
        {
            ImGui.TextUnformatted("滑鼠停留：無");
        }

        foreach (var nr in _tree.Node("Player actions"))
        {
            DrawFilteredActions("Hostile + friendly", a => a.IsPlayerAction && a.CanTargetHostile && (a.CanTargetSelf || a.CanTargetParty || a.CanTargetAlliance || a.CanTargetAlly || a.CanTargetOwnPet || a.CanTargetPartyPet));
        }
    }

    public void DrawDutyActions()
    {
        var cd = EventFramework.Instance()->DirectorModule.ActiveContentDirector;
        if (cd == null)
        {
            ImGui.TextUnformatted("找不到 content director");
            return;
        }
        ImGui.TextUnformatted($"Excel 列：等待中={cd->DutyActionManager.PendingContentExActionRowId}，目前={cd->DutyActionManager.CurrentContentExActionRowId}");
        ImGui.TextUnformatted($"有效欄位數：{cd->DutyActionManager.NumValidSlots}，技能存在={cd->DutyActionManager.ActionActive[0] && cd->DutyActionManager.NumValidSlots > 0}");
        for (int i = 0; i < cd->DutyActionManager.NumValidSlots; ++i)
        {
            var chargeText = i < 2 ? $"{cd->DutyActionManager.CurCharges[i]}/{cd->DutyActionManager.MaxCharges[i]}" : "?/?";
            ImGui.TextUnformatted($"[{i}]：技能={new ActionID(ActionType.Spell, cd->DutyActionManager.ActionId[i])}，可用={cd->DutyActionManager.ActionActive[i]}，充能={chargeText}");
        }
    }

    public void DrawAutoAttack()
    {
        var aa = UIState.Instance()->WeaponState.AutoAttackState.IsAutoAttacking;
        if (_autoAttack != aa)
            Service.Log($"AA state changed: {_autoAttack} -> {aa}");
        _autoAttack = aa;
        ImGui.TextUnformatted($"普通攻擊：{aa}");
    }

    private void DrawStatus(string prompt, ActionID action, bool checkRecast, bool checkCasting)
    {
        uint extra;
        var status = _amex.GetActionStatus(action, Service.ClientState.LocalPlayer?.TargetObjectId ?? 0xE0000000, checkRecast, checkCasting, &extra);
        ImGui.TextUnformatted($"{prompt}: {status} [{extra}] '{Service.LuminaRow<Lumina.Excel.Sheets.LogMessage>(status)?.Text}'");
    }

    private void DrawFilteredActions(string tag, Func<Lumina.Excel.Sheets.Action, bool> filter)
    {
        foreach (var nr in _tree.Node(tag))
        {
            foreach (var a in Service.LuminaSheet<Lumina.Excel.Sheets.Action>()!.Where(filter))
            {
                _tree.LeafNode($"#{a.RowId} {a.Name}");
            }
        }
    }

    //private byte SetAutoAttackDetour(byte* self, byte value, byte sendPacket, byte isInstant)
    //{
    //    if (*self != 0 || value != 0)
    //        Service.Log($"SAA: {*self} -> {value} ({sendPacket}, {isInstant})");
    //    return _hook.Original(self, value, sendPacket, isInstant);
    //}
}
