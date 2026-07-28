using BossMod.Autorotation;
using BossMod.Autorotation.xan;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace BossMod;

sealed class MainDebugWindow(WorldState ws, RotationModuleManager autorot, ZoneModuleManager zmm, ActionManagerEx amex, MovementOverride move, AIHintsBuilder hintBuilder, IDalamudPluginInterface dalamud) : UIWindow("Boss mod debug UI", false, new(300, 200))
{
    private readonly DebugObstacles _debugObstacles = new(hintBuilder.Obstacles, dalamud);
    private readonly DebugObjects _debugObjects = new();
    private readonly DebugParty _debugParty = new();
    private readonly DebugMapEffect _debugMapEffect = new(ws);
    private readonly DebugGraphics _debugGraphics = new();
    private readonly DebugAction _debugAction = new(ws, amex);
    private readonly DebugHate _debugHate = new(ws);
    private readonly DebugInput _debugInput = new(autorot, move);
    private readonly DebugAutorotation _debugAutorot = new(autorot);
    private readonly DebugAddon _debugAddon = new();
    private readonly DebugTiming _debugTiming = new();
    private readonly DebugTeleport _debugTeleport = new();
    private readonly DebugCollision _debugCollision = new();
    private readonly DebugQuests _debugQuests = new();

    protected override void Dispose(bool disposing)
    {
        _debugAction.Dispose();
        _debugInput.Dispose();
        _debugAddon.Dispose();
        _debugMapEffect.Dispose();
        _debugCollision.Dispose();
        base.Dispose(disposing);
    }

    public override unsafe void Draw()
    {
        var playerCID = UIState.Instance()->PlayerState.ContentId;
        var player = Service.ClientState.LocalPlayer;
        ImGui.TextUnformatted($"目前地區：{ws.CurrentZone}，玩家=0x{(ulong)Utils.GameObjectInternal(player):X}，角色CID={playerCID:X}，座標 = {Utils.Vec3String(player?.Position ?? new Vector3())}");
        // ImGui.TextUnformatted($"ID scramble: {Network.IDScramble.Delta} = {*Network.IDScramble.OffsetAdjusted} - {*Network.IDScramble.OffsetBaseFixed} - {*Network.IDScramble.OffsetBaseChanging}");
        ImGui.TextUnformatted($"玩家模式：{(player is null ? "No player found" : Utils.CharacterInternal(player)->Mode.ToString())}");

        var eventFwk = FFXIVClientStructs.FFXIV.Client.Game.Event.EventFramework.Instance();
        var instanceDirector = eventFwk != null ? eventFwk->GetInstanceContentDirector() : null;
        ImGui.TextUnformatted($"副本剩餘時間：{(instanceDirector != null ? $"{instanceDirector->ContentDirector.ContentTimeLeft:f1}" : "n/a")}");

        if (ImGui.Button("執行完整傾印"))
        {
            DebugObjects.DumpObjectTable();
            DebugGraphics.DumpScene();
        }

        if (ImGui.CollapsingHeader("障礙物"))
        {
            _debugObstacles.Draw();
        }
        if (ImGui.CollapsingHeader("完整物件清單"))
        {
            _debugObjects.DrawObjectTable();
        }
        if (ImGui.CollapsingHeader("UI 物件清單"))
        {
            _debugObjects.DrawUIObjects();
        }
        if (ImGui.CollapsingHeader("狀態"))
        {
            DrawStatuses();
        }
        if (ImGui.CollapsingHeader("詠唱中的敵人"))
        {
            DrawCastingEnemiesList();
        }
        if (ImGui.CollapsingHeader("小隊"))
        {
            _debugParty.Draw(false);
        }
        if (ImGui.CollapsingHeader("小隊（任務記錄器）"))
        {
            _debugParty.Draw(true);
        }
        if (ImGui.CollapsingHeader("技能效果"))
        {
            DrawEffects();
        }
        if (ImGui.CollapsingHeader("地圖效果"))
        {
            _debugMapEffect.Draw();
        }
        if (ImGui.CollapsingHeader("自動循環"))
        {
            _debugAutorot.Draw();
        }
        if (ImGui.CollapsingHeader("小隊血量"))
        {
            DrawPartyHealth();
        }
        if (ImGui.CollapsingHeader("單人任務模組"))
        {
            if (zmm.ActiveModule is QuestBattle.QuestBattle qb)
                qb.DrawDebugInfo();
        }
        if (ImGui.CollapsingHeader("圖形場景"))
        {
            _debugGraphics.DrawSceneTree();
        }
        if (ImGui.CollapsingHeader("圖形監看"))
        {
            _debugGraphics.DrawWatchedMods();
        }
        if (ImGui.CollapsingHeader("矩陣"))
        {
            _debugGraphics.DrawMatrices();
        }
        if (Camera.Instance != null && ImGui.CollapsingHeader("遊戲內浮動視窗"))
        {
            _debugGraphics.DrawOverlay();
        }
        if (ImGui.CollapsingHeader("技能管理器（擴充）"))
        {
            _debugAction.DrawActionManagerExtensions();
        }
        if (ImGui.CollapsingHeader("技能"))
        {
            _debugAction.DrawActionData();
        }
        if (ImGui.CollapsingHeader("任務技能"))
        {
            _debugAction.DrawDutyActions();
        }
        if (ImGui.CollapsingHeader("普通攻擊"))
        {
            _debugAction.DrawAutoAttack();
        }
        if (ImGui.CollapsingHeader("仇恨"))
        {
            _debugHate.Draw();
        }
        if (ImGui.CollapsingHeader("目標"))
        {
            DrawTargets();
        }
        if (ImGui.CollapsingHeader("輸入"))
        {
            _debugInput.Draw();
        }
        if (ImGui.CollapsingHeader("標記"))
        {
            DrawMarkers();
        }
        if (ImGui.CollapsingHeader("玩家屬性"))
        {
            DrawPlayerAttributes();
        }
        if (ImGui.CollapsingHeader("倒數計時"))
        {
            DrawCountdown();
        }
        if (ImGui.CollapsingHeader("Addon／agent"))
        {
            _debugAddon.Draw();
        }
        if (ImGui.CollapsingHeader("時序"))
        {
            _debugTiming.Draw();
        }
        if (ImGui.CollapsingHeader("視窗系統"))
        {
            DrawWindowSystem();
        }
        if (ImGui.CollapsingHeader("碰撞"))
        {
            _debugCollision.Draw();
        }
        if (ImGui.CollapsingHeader("極限技"))
        {
            DrawLimitBreak();
        }
        if (ImGui.CollapsingHeader("任務"))
        {
            _debugQuests.Draw();
        }
        if (ImGui.CollapsingHeader("傳送"))
        {
            _debugTeleport.Draw();
        }
    }

    private unsafe void DrawStatuses()
    {
        var player = (Character*)GameObjectManager.Instance()->Objects.IndexSorted[0].Value;
        if (player == null)
            return;

        ImGui.TextUnformatted($"強制移動方向：{MovementOverride.ForcedMovementDirection->Radians()}");
        ImGui.SameLine();
        if (ImGui.Button("加入迷向"))
            player->GetStatusManager()->SetStatus(20, 3909, 20.0f, 100, (GameObjectId)0xE0000000, true);
        ImGui.SameLine();
        if (ImGui.Button("加入薄冰"))
            player->GetStatusManager()->SetStatus(20, 911, 20.0f, 50, (GameObjectId)0xE0000000, true); // param = distance * 10
        ImGui.SameLine();
        if (ImGui.Button("加入旋轉"))
            player->GetStatusManager()->SetStatus(20, 2973, 20.0f, 7, (GameObjectId)0xE0000000, true);

        if (ImGui.Button("清除暫時狀態"))
            player->GetStatusManager()->RemoveStatus(20);

        ImGui.SameLine();
        ImGui.TextUnformatted($"強制移動方向：{ws.Client.ForcedMovementDirection}");

        ImGui.TextUnformatted($"玩家移動速度：{ws.Client.MoveSpeed:f2}");

        foreach (var elem in ws.Actors)
        {
            var obj = (elem.InstanceID >> 32) == 0 ? Service.ObjectTable.SearchById((uint)elem.InstanceID) : null;
            if (ImGui.TreeNode(Utils.ObjectString(obj!)))
            {
                if (obj is IBattleChara chara)
                {
                    foreach (var status in chara.StatusList)
                    {
                        var src = status.SourceObject != null ? Utils.ObjectString(status.SourceObject) : "none";
                        ImGui.TextUnformatted($"{status.StatusId}「{status.GameData.Value.Name}」：參數={status.Param}，層數={status.Param}，剩餘={status.RemainingTime:f2}，來源={src}（{status.SourceId:X8}）");
                    }
                }
                ImGui.TreePop();
            }
        }
    }

    private void DrawCastingEnemiesList()
    {
        ImGui.BeginTable("enemies", 7, ImGuiTableFlags.Resizable);
        ImGui.TableSetupColumn("詠唱者");
        ImGui.TableSetupColumn("目標");
        ImGui.TableSetupColumn("技能");
        ImGui.TableSetupColumn("時間");
        ImGui.TableSetupColumn("位置");
        ImGui.TableSetupColumn("座標");
        ImGui.TableSetupColumn("旋轉");
        ImGui.TableHeadersRow();
        foreach (var elem in ws.Actors)
        {
            if (elem.CastInfo == null || elem.IsAlly)
                continue;

            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(Utils.ObjectString(elem.InstanceID));
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(Utils.ObjectString(elem.CastInfo.TargetID));
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(elem.CastInfo.Action.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(Utils.CastTimeString(elem.CastInfo, ws.CurrentTime));
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(Utils.Vec3String(elem.CastInfo.Location));
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(elem.Position.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(elem.CastInfo.Rotation.ToString());
        }
        ImGui.EndTable();
    }

    private unsafe void DrawEffects()
    {
        var player = Service.ClientState.LocalPlayer;
        if (player == null)
            return;

        var aeh = ((BattleChara*)player.Address)->GetActionEffectHandler();
        if (aeh == null)
            return;

        ImGui.TextUnformatted($"效果處理器位址：{(nint)aeh:X}");

        ImGui.BeginTable("effects", 6, ImGuiTableFlags.Resizable | ImGuiTableFlags.RowBg);
        ImGui.TableSetupColumn("序號", ImGuiTableColumnFlags.WidthFixed, 30);
        ImGui.TableSetupColumn("索引", ImGuiTableColumnFlags.WidthFixed, 30);
        ImGui.TableSetupColumn("技能");
        ImGui.TableSetupColumn("來源");
        ImGui.TableSetupColumn("目標");
        ImGui.TableSetupColumn("效果");
        ImGui.TableHeadersRow();
        foreach (var entry in aeh->IncomingEffects)
        {
            if (entry.ActionId == 0)
                continue;

            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(entry.GlobalSequence.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(entry.TargetIndex.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{new ActionID((ActionType)entry.ActionType, entry.ActionId)} ({entry.SpellId})");
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{entry.Source.Id:X} confirmed={entry.SourceConfirmed}");
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{entry.Target.Id:X} confirmed={entry.TargetConfirmed}");
            ImGui.TableNextColumn();
            foreach (var eff in entry.Effects.Effects)
            {
                if (eff.Type > 0)
                    ImGui.TextUnformatted($"{(ActionEffectType)eff.Type} {eff.Param0:X2} {eff.Param1:X2} {eff.Param2:X2} {eff.Param3:X2} {eff.Param4:X2} {eff.Value}");
            }
        }
        ImGui.EndTable();
    }

    private readonly TrackPartyHealth _partyHealth = new(ws);

    private void DrawPartyHealth()
    {
        _partyHealth.Update(autorot.Hints);

        var overall = _partyHealth.PartyHealth;

        ImGui.TextUnformatted($"平均：{overall.AvgCurrent * 100:f1}（目前）/ {overall.AvgPredicted * 100:f1}（預測）");
        ImGui.TextUnformatted($"標準差：{overall.StdDevCurrent:f3}（目前）/ {overall.StdDevCurrent:f3}（預測）");

        ImGui.BeginTable("partyhealth", 4, ImGuiTableFlags.Resizable);
        ImGui.TableSetupColumn("名稱");
        ImGui.TableSetupColumn("血量");
        ImGui.TableSetupColumn("類型");
        ImGui.TableHeadersRow();
        foreach (var (_, actor) in _partyHealth.TrackedMembers)
        {
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(actor.Name);
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{actor.HPMP.CurHP} ({actor.PendingHPDifference:+#;-#;+0}) / {actor.HPMP.MaxHP} ({actor.HPRatio:#0.#%} / {actor.PendingHPRatio:#0.#%})");
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{actor.Type}");
            ImGui.TableNextRow();
        }
        ImGui.EndTable();
    }

    private unsafe void DrawTargets()
    {
        var cursorPos = amex.GetWorldPosUnderCursor();
        ImGui.TextUnformatted($"游標下的世界座標：{(cursorPos == null ? "n/a" : Utils.Vec3String(cursorPos.Value))}");

        var player = Service.ClientState.LocalPlayer;
        var selfPos = player?.Position ?? new();
        var targPos = Service.ClientState.LocalPlayer?.TargetObject?.Position ?? new();
        var angle = player?.Rotation.Radians() ?? default; //Angle.FromDirection(new((targPos - selfPos).XZ()));
        var ts = FFXIVClientStructs.FFXIV.Client.Game.Control.TargetSystem.Instance();
        DrawTarget("Target", ts->Target, selfPos, angle);
        DrawTarget("Soft target", ts->SoftTarget, selfPos, angle);
        DrawTarget("GPose target", ts->GPoseTarget, selfPos, angle);
        DrawTarget("Mouseover", ts->MouseOverTarget, selfPos, angle);
        DrawTarget("Focus", ts->FocusTarget, selfPos, angle);
        var mouseover = FFXIVClientStructs.FFXIV.Client.UI.Misc.PronounModule.Instance()->UiMouseOverTarget;
        ImGui.TextUnformatted($"UI 滑鼠停留：{Utils.ObjectString(mouseover != null ? mouseover->EntityId : 0)}");

        if (ImGui.Button("選取最近的敵人"))
        {
            var closest = Service.ObjectTable.Where(o => o.ObjectKind == Dalamud.Game.ClientState.Objects.Enums.ObjectKind.BattleNpc && o.SubKind == 5).MinBy(o => (o.Position - selfPos).LengthSquared());
            if (closest != null)
                Service.TargetManager.Target = closest;
        }
    }

    private unsafe void DrawTarget(string kind, GameObject* obj, Vector3 selfPos, Angle refAngle)
    {
        if (obj == null)
            return;

        var selfToObj = (Vector3)obj->Position - selfPos;
        var dist = selfToObj.Length();
        var angle = Angle.FromDirection(new(selfToObj.XZ())) - refAngle;
        var visHalf = Angle.Asin(obj->HitboxRadius / dist);
        ImGui.TextUnformatted($"{kind}：#{obj->ObjectIndex} {Utils.ObjectString(obj->EntityId)} {obj->BaseId}:{obj->GetNameId()}，判定半徑={obj->HitboxRadius}（{visHalf}），距離={dist}，角度={angle}（{Math.Max(0, angle.Abs().Rad - visHalf.Rad).Radians()}）");
    }

    private static readonly string[] FieldMarkers = ["A", "B", "C", "D", "1", "2", "3", "4"];

    private unsafe void DrawMarkers()
    {
        var markers = MarkingController.Instance();
        using (ImRaii.Table("Field", 2))
        {
            for (var i = 0; i < markers->FieldMarkers.Length; i++)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text(FieldMarkers[i]);
                ImGui.TableNextColumn();
                ImGui.Text(markers->FieldMarkers[i].Active ? markers->FieldMarkers[i].Position.ToString() : "-");
            }
        }

        using (ImRaii.Table("Target", 2))
        {
            for (var i = 0; i < markers->Markers.Length; i++)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text($"{i} ???");
                ImGui.TableNextColumn();
                ImGui.Text(markers->Markers[i].ObjectId.ToString("X8"));
            }
        }
    }

    private unsafe void DrawPlayerAttributes()
    {
        if (ImGui.Button("清除試作"))
        {
            Utils.WriteField((void*)Service.Condition.Address, (int)Dalamud.Game.ClientState.Conditions.ConditionFlag.OnFreeTrial, false);
        }

        var uiState = UIState.Instance();
        var level = (uint)uiState->PlayerState.CurrentLevel;
        var paramGrow = Service.LuminaRow<Lumina.Excel.Sheets.ParamGrow>(level);
        if (paramGrow != null)
        {
            ImGui.TextUnformatted($"等級：{level}，基礎速度={paramGrow.Value.BaseSpeed}，等級修正={paramGrow.Value.LevelModifier}");
            var sksValue = uiState->PlayerState.Attributes[45];
            var spsValue = uiState->PlayerState.Attributes[46];
            var sksMod = 130 * (paramGrow.Value.BaseSpeed - sksValue) / paramGrow.Value.LevelModifier + 1000;
            var spsMod = 130 * (paramGrow.Value.BaseSpeed - spsValue) / paramGrow.Value.LevelModifier + 1000;
            var hasteValue = uiState->PlayerState.Attributes[47];
            ImGui.TextUnformatted($"技能速度：數值={sksValue}，修正={sksMod}，GCD={2500 * sksMod / 1000}");
            ImGui.TextUnformatted($"詠唱速度：數值={spsValue}，修正={spsMod}，GCD={2500 * spsMod / 1000}");
            ImGui.TextUnformatted($"加速：數值={hasteValue}，GCD-技速={2500 * sksMod / 1000 * hasteValue / 100}，GCD-咏速={2500 * spsMod / 1000 * hasteValue / 100}");
        }

        ImGui.BeginTable("attrs", 2);
        ImGui.TableSetupColumn("索引");
        ImGui.TableSetupColumn("數值");
        ImGui.TableHeadersRow();
        for (var i = 0; i < 74; ++i)
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(i.ToString());
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(uiState->PlayerState.Attributes[i].ToString());
        }
        ImGui.EndTable();
    }

    private unsafe void DrawCountdown()
    {
        var agent = AgentCountDownSettingDialog.Instance();
        ImGui.TextUnformatted($"運作中：{agent->Active}（顯示倒數={agent->ShowingCountdown}）");
        ImGui.TextUnformatted($"發起者：{Utils.ObjectString(agent->InitiatorId)}");
        ImGui.TextUnformatted($"剩餘時間：{agent->TimeRemaining:f3}");
    }

    private void DrawWindowSystem()
    {
        ImGui.TextUnformatted($"有任一視窗取得焦點：{Service.WindowSystem!.HasAnyFocus}");
        foreach (var w in Service.WindowSystem.Windows)
        {
            ImGui.TextUnformatted($"{w.WindowName}: focus={w.IsFocused}");
        }
    }

    private unsafe void DrawLimitBreak()
    {
        var lb = LimitBreakController.Instance();
        ImGui.TextUnformatted($"數值：{lb->CurrentUnits}/{lb->BarUnits}（{lb->BarCount} 條）");
        ImGui.TextUnformatted($"PVP：{lb->IsPvP}");
    }
}
