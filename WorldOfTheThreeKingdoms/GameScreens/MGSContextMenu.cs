using System;
using System.Collections.Generic;
//using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using GameFreeText;
using GameGlobal;
using GameObjects;
using GameObjects.FactionDetail;
using GameObjects.PersonDetail;
using GameObjects.SectionDetail;
using GameObjects.TroopDetail;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PluginInterface;
using WorldOfTheThreeKingdoms.GameLogic;
using WorldOfTheThreeKingdoms.GameScreens;
using WorldOfTheThreeKingdoms.GameScreens.ScreenLayers;
using WorldOfTheThreeKingdoms.Resources;
using GameManager;

//using GameObjects.PersonDetail.PersonMessages;

namespace WorldOfTheThreeKingdoms.GameScreens
{
    partial class MainGameScreen : Screen
    {
        private void ContextMenuRightClick()
        {
            if ((this.Plugins.ContextMenuPlugin != null) && (this.PeekUndoneWork().Kind == UndoneWorkKind.None))
            {
                if (((this.CurrentArchitecture != null) && (this.CurrentTroop != null)) && ((Session.GlobalVariables.SkyEye || Session.Current.Scenario.NoCurrentPlayer) || Session.Current.Scenario.CurrentPlayer.IsPositionKnown(this.position)))
                {
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("ArchitectureTroopRightClick");
                        this.bianduiLiebiaoBiaoji = "ArchitectureTroopRightClick";
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                    }
                }
                else if ((((((this.CurrentRouteway != null) && (Session.GlobalVariables.CurrentMapLayer == MapLayerKind.Routeway)) && (Session.Current.Scenario.IsCurrentPlayer(this.CurrentRouteway.BelongedFaction) && (this.CurrentRouteway.StartArchitecture != null))) && (((this.CurrentRouteway.DestinationArchitecture == null) || !this.CurrentRouteway.StartArchitecture.BelongedSection.AIDetail.AutoRun) || (this.CurrentRouteway.Building || (this.CurrentRouteway.LastActivePointIndex >= 0)))) && (this.CurrentTroop != null)) && ((Session.GlobalVariables.SkyEye || Session.Current.Scenario.NoCurrentPlayer) || Session.Current.Scenario.CurrentPlayer.IsPositionKnown(this.position)))
                {
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("TroopRoutewayRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "TroopRoutewayRightClick";
                    }
                }
                else if ((this.CurrentTroop != null) && ((Session.GlobalVariables.SkyEye || Session.Current.Scenario.NoCurrentPlayer) || Session.Current.Scenario.CurrentPlayer.IsPositionKnown(this.position)))
                {
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentTroop);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("TroopRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "TroopRightClick";
                    }
                }
                else if ((this.CurrentArchitecture != null) && ((Session.GlobalVariables.SkyEye || Session.Current.Scenario.NoCurrentPlayer) || Session.Current.Scenario.CurrentPlayer.IsPositionKnown(this.position)))
                {
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentArchitecture);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("ArchitectureRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "ArchitectureRightClick";
                    }
                }
                else if (((((this.CurrentRouteway != null) && (Session.GlobalVariables.CurrentMapLayer == MapLayerKind.Routeway)) && (Session.Current.Scenario.IsCurrentPlayer(this.CurrentRouteway.BelongedFaction) && (this.CurrentRouteway.StartArchitecture != null))) && (((this.CurrentRouteway.DestinationArchitecture == null) || !this.CurrentRouteway.StartArchitecture.BelongedSection.AIDetail.AutoRun) || (this.CurrentRouteway.Building || (this.CurrentRouteway.LastActivePointIndex >= 0)))) && ((Session.GlobalVariables.SkyEye || Session.Current.Scenario.NoCurrentPlayer) || Session.Current.Scenario.CurrentPlayer.IsPositionKnown(this.position)))
                {
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentRouteway);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("RoutewayRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "RoutewayRightClick";
                    }
                }
                else if (!this.Plugins.ContextMenuPlugin.IsShowing)
                {
                    this.Plugins.ContextMenuPlugin.IsShowing = true;
                    this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this);
                    this.Plugins.ContextMenuPlugin.SetMenuKindByName("MapRightClick");
                    this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                    this.bianduiLiebiaoBiaoji = "MapRightClick";
                }
            }
        }


        private void ShowOffensiveLevel()
        {
            var scenario = Session.Current.Scenario;
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle("电脑进攻性");
            dialog.Clear();
            string[] names = { "普通（原有规则）", "积极（更早出兵）", "凶猛（多城增援）", "群狼（持续围攻）", "群狼·地狱（多线强攻）" };
            for (int i = 0; i < names.Length; i++)
            {
                int level = i;
                dialog.AddOption((scenario.OffensiveLevel == level ? "当前 " : "") + names[i], null, delegate
                {
                    if (scenario.OffensiveLevel == level) return;
                    scenario.OffensiveLevel = level;
                    scenario.JustSaved = false;
                });
            }
            dialog.AddOption("关闭", null, delegate { });
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private void ShowOfficerCleanup()
        {
            var scenario = Session.Current.Scenario;
            var settings = scenario.OfficerCleanup;
            var scan = settings.Scan(scenario);
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle("虚拟武将管理");
            dialog.Clear();
            dialog.AddOption("手动清理（可勾选 " + scan.Selectable.Count + " 人，共 " + scan.Identified.Count + " 人）", null,
                delegate { ConfirmOfficerCleanup(scan, false); });
            dialog.AddOption("扫描旧存档虚拟武将", null, ShowLegacyScan);
            dialog.AddOption("指定保留武将", null, delegate { SetOfficerProtection(true); });
            dialog.AddOption("取消指定保留", null, delegate { SetOfficerProtection(false); });
            dialog.AddOption("年末自动清理：" + (settings.Automatic ? "开" : "关"), null, delegate
            {
                if (!settings.Automatic)
                {
                    ConfirmOfficerCleanup(scan, true);
                    return;
                }
                settings.Automatic = false;
                scenario.JustSaved = false;
                ShowOfficerCleanup();
            });
            dialog.AddOption("五维最高值低于 " + settings.AbilityLimit, null,
                delegate { EditOfficerLimit(150, n => settings.AbilityLimit = n); });
            dialog.AddOption("且五维总和低于 " + settings.TotalLimit, null,
                delegate { EditOfficerLimit(750, n => settings.TotalLimit = n); });
            dialog.AddOption("年末超过 " + settings.AnnualThreshold + " 人才清理", null,
                delegate { EditOfficerLimit(99999, n => settings.AnnualThreshold = n); });
            dialog.AddOption("生成上限（0 不限）：" + settings.PopulationLimit, null,
                delegate { EditOfficerLimit(99999, n => settings.PopulationLimit = n); });
            dialog.AddOption("关闭", null, delegate { });
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private void EditOfficerLimit(int max, Action<int> apply)
        {
            var input = this.Plugins.NumberInputerPlugin;
            input.SetScale(1);
            input.SetMax(max);
            input.SetMapPosition(ShowPosition.Center);
            input.SetDepthOffset(-0.01f);
            input.SetEnterFunction(delegate
            {
                if (input.Number < 0 || input.Number > max) return;
                apply(input.Number);
                Session.Current.Scenario.JustSaved = false;
            });
            input.IsShowing = true;
        }

        private void OfficerCleanupMessage(string message)
        {
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle("虚拟武将管理");
            dialog.Clear();
            dialog.AddOption(message, null, ShowOfficerCleanup);
            dialog.AddOption("关闭", null, delegate { });
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private void ShowOfficerPreview(PersonList list)
        {
            if (list.Count == 0)
            {
                OfficerCleanupMessage("当前无可清理武将，旧档请单独扫描");
                return;
            }
            ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse,
                true, true, false, false, list, null, "清理预览（" + list.Count + "人）", "");
        }

        private void ShowRetentionReasons(VirtualOfficerCleanup.CleanupScan scan)
        {
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle("首项保留原因");
            dialog.Clear();
            dialog.AddOption("可清理 " + scan.Candidates.Count + " 人，点击下方原因查看名单", null, ShowOfficerCleanup);
            foreach (var group in scan.Retained)
            {
                var reason = group.Key;
                var officers = group.Value;
                dialog.AddOption(reason + "（" + officers.Count + " 人）", null, delegate
                {
                    ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse,
                        true, true, false, false, officers, null, "保留：" + reason, "");
                });
            }
            dialog.AddOption("返回管理", null, ShowOfficerCleanup);
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private void ConfirmOfficerCleanup(VirtualOfficerCleanup.CleanupScan scan, bool automatic)
        {
            var preview = scan.Candidates;
            if (!automatic && scan.Selectable.Count == 0)
            {
                if (scan.Retained.Count > 0) ShowRetentionReasons(scan);
                else OfficerCleanupMessage("暂无新生成武将，旧档请点扫描旧存档");
                return;
            }
            var scenario = Session.Current.Scenario;
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle(automatic ? "开启自动清理？" : "手动清理");
            dialog.Clear();
            dialog.AddOption("取消并返回", null, ShowOfficerCleanup);
            if (!automatic)
                dialog.AddOption("勾选删除（忽略五维限制）", null, delegate { SelectOfficersForRemoval(scan, false); });
            if (preview.Count > 0)
                dialog.AddOption("查看符合五维条件的 " + preview.Count + " 人", null, delegate { ShowOfficerPreview(preview); });
            if (scan.Retained.Count > 0)
                dialog.AddOption("查看保留原因及名单", null, delegate { ShowRetentionReasons(scan); });
            if (automatic)
            {
                dialog.AddOption("开启全图年末清理（超过 " + scenario.OfficerCleanup.AnnualThreshold + " 人时执行）", null, delegate
                {
                    scenario.OfficerCleanup.Automatic = true;
                    scenario.JustSaved = false;
                    ShowOfficerCleanup();
                });
            }
            else if (preview.Count > 0)
            {
                dialog.AddOption("按条件批量清理 " + preview.Count + " 人", null,
                    delegate { ConfirmRemoval(preview, false, false); });
            }
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private GameScenario ReadOriginalScenario(GameScenario scenario)
        {
            const string directory = @"Content\Data\Scenario\";
            var list = Tools.SimpleSerializer.DeserializeJsonFile<List<Scenario>>(directory + "Scenarios.json", false);
            var matches = list?.Where(s => s.Title == scenario.ScenarioTitle).ToList();
            if (matches == null || matches.Count != 1) return null;
            string name = matches[0].Name;
            if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(new[] { '/', '\\', ':' }) >= 0) return null;
            // 只反序列化原剧本，不调用会替换当前游戏会话的 LoadScenarioData。
            return Tools.SimpleSerializer.DeserializeJsonFile<GameScenario>(directory + name + ".json", false);
        }

        private void ShowLegacyScan()
        {
            var scenario = Session.Current.Scenario;
            VirtualOfficerCleanup.CleanupScan scan;
            try
            {
                scan = scenario.OfficerCleanup.ScanLegacy(scenario, ReadOriginalScenario(scenario));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                scan = null;
            }
            if (scan == null)
            {
                OfficerCleanupMessage("无法核对原剧本或人物资料，已停止扫描");
                return;
            }
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle("旧档虚拟武将");
            dialog.Clear();
            dialog.AddOption("全图在场 " + scenario.AvailablePersons.Count + " 人，疑似虚拟 " + scan.Identified.Count + " 人",
                null, ShowOfficerCleanup);
            dialog.AddOption("保留 " + (scan.Identified.Count - scan.Candidates.Count) + " 人，待清理 " +
                scan.Candidates.Count + " 人", null, ShowOfficerCleanup);
            if (scan.Retained.Count > 0)
                dialog.AddOption("查看保留原因及名单", null, delegate { ShowRetentionReasons(scan); });
            if (scan.Identified.Count > 0)
            {
                dialog.AddOption("指定保留", null, delegate { SetOfficerProtection(true, scan.Identified); });
                dialog.AddOption("取消指定保留", null, delegate { SetOfficerProtection(false, scan.Identified); });
            }
            if (scan.Selectable.Count > 0)
                dialog.AddOption("勾选删除（可选 " + scan.Selectable.Count + " 人，忽略五维）", null,
                    delegate { SelectOfficersForRemoval(scan, true); });
            if (scan.Candidates.Count > 0)
            {
                dialog.AddOption("查看待清理名单", null, delegate { ShowOfficerPreview(scan.Candidates); });
                dialog.AddOption("手动清理（需备份和确认）", null, delegate { ConfirmRemoval(scan.Candidates, true, false); });
            }
            dialog.AddOption("返回管理", null, ShowOfficerCleanup);
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        // 列表关闭并弹出 Frame 后再打开确认框，避免破坏界面栈。
        private Action pendingOfficerConfirmation;

        private void SelectOfficersForRemoval(VirtualOfficerCleanup.CleanupScan scan, bool legacy)
        {
            ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.DismissOfficer,
                false, true, true, true, scan.Selectable, null, "勾选删除（忽略五维，确认后生效）", "");
            this.Plugins.GameFramePlugin.SetOKFunction(delegate
            {
                var selected = scan.SelectedOfficers();
                if (selected.Count > 0)
                    pendingOfficerConfirmation = delegate { ConfirmRemoval(selected, legacy, true); };
            });
        }

        private void ConfirmRemoval(PersonList preview, bool legacy, bool manualSelection)
        {
            var dialog = this.Plugins.OptionDialogPlugin;
            dialog.SetStyle("Small");
            dialog.SetTitle(legacy ? "旧档推断可能有误" : "确认永久移除？");
            dialog.Clear();
            dialog.AddOption("取消并返回", null, ShowOfficerCleanup);
            dialog.AddOption("查看" + (manualSelection ? "已勾选" : "符合条件的") + preview.Count + " 人",
                null, delegate
                {
                    ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.DismissOfficer,
                        true, true, false, false, preview, null, "核对名单（确定后返回确认）", "");
                    this.Plugins.GameFramePlugin.SetOKFunction(delegate
                    {
                        pendingOfficerConfirmation = delegate { ConfirmRemoval(preview, legacy, manualSelection); };
                    });
                });
            string scope = manualSelection ? "仅移除勾选的 " : "全图按条件移除 ";
            dialog.AddOption((legacy ? "备份后" : "") + scope + preview.Count + " 人", null, delegate
            {
                var scenario = Session.Current.Scenario;
                if (!legacy)
                {
                    int count = scenario.OfficerCleanup.Confirm(scenario, preview, manualSelection);
                    OfficerCleanupMessage("已移除 " + count + " 人，返回管理");
                    return;
                }
                string backup;
                GameScenario original;
                try
                {
                    backup = BackupBeforeLegacyCleanup(scenario);
                    original = backup == null ? null : ReadOriginalScenario(scenario);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    backup = null;
                    original = null;
                }
                if (backup == null || original == null)
                {
                    OfficerCleanupMessage("备份或核对失败，未清理。请检查空存档位");
                    return;
                }
                int removed = scenario.OfficerCleanup.ConfirmLegacy(scenario, original, preview, manualSelection);
                OfficerCleanupMessage("已备份至 " + backup + "，移除 " + removed + " 人");
            });
            dialog.EndAddOptions();
            dialog.ShowOptionDialog(ShowPosition.Center);
        }

        private string BackupBeforeLegacyCleanup(GameScenario scenario)
        {
            if (!scenario.SaveAvail()) return null;
            const string index = @"Save\Saves.json";
            if (Platforms.Platform.Current.UserFileExist(new[] { index })[0] &&
                Tools.SimpleSerializer.DeserializeJsonFile<List<Scenario>>(index, true) == null) return null;
            var saves = GameScenario.LoadScenarioSaves();
            for (int i = GameScenario.savemaxcounts; i > 0; i--)
            {
                string name = "Save" + i.ToString("00");
                string file = name + this.SaveFileExtension;
                string path = @"Save\" + file;
                if (!string.IsNullOrEmpty(saves[i].Name) || Platforms.Platform.Current.UserFileExist(new[] { path })[0])
                    continue;
                // 平台写文件可能吞掉异常，须回读存档和索引，不能仅依赖 JustSaved。
                bool wasSaved = scenario.JustSaved;
                try
                {
                    this.SaveGameToDisk(file);
                    var copy = Tools.SimpleSerializer.DeserializeJsonFile<GameScenario>(path, true);
                    if (!VirtualOfficerCleanup.MatchesBackup(scenario, copy) ||
                        GameScenario.LoadScenarioSaves()[i].Name != name) return null;
                }
                finally
                {
                    scenario.JustSaved = wasSaved;
                }
                return name;
            }
            return null;
        }

        private void SetOfficerProtection(bool keep, PersonList legacy = null)
        {
            var scenario = Session.Current.Scenario;
            var officers = new PersonList();
            foreach (Person p in legacy ?? scenario.AvailablePersons)
                if ((legacy != null || p.GeneratedBySearchOrRecruitment) && p.Alive && p.Available && p.KeepVirtualOfficer != keep)
                    officers.Add(p);
            if (officers.Count == 0)
            {
                OfficerCleanupMessage(keep ? "没有可指定的虚拟武将" : "没有已指定保留的武将");
                return;
            }
            ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.DismissOfficer,
                false, true, true, true, officers, null, keep ? "指定保留武将" : "取消指定保留", "");
            this.Plugins.GameFramePlugin.SetOKFunction(delegate
            {
                foreach (Person p in officers)
                    if (p.Selected) p.KeepVirtualOfficer = keep;
                scenario.JustSaved = false;
            });
        }

        private void HandleContextMenuResult(ContextMenuResult result)
        {
            GameDelegates.VoidFunction function = null;
            GameDelegates.VoidFunction function2 = null;
            GameDelegates.VoidFunction function3 = null;
            GameDelegates.VoidFunction function4 = null;
            GameDelegates.VoidFunction function5 = null;
            GameDelegates.VoidFunction function6 = null;
            this.bianduiLiebiaoBiaoji = "";
            this.Plugins.BianduiLiebiao.IsShowing = false;
            this.Plugins.youcelanPlugin.IsShowing = true;
            this.Plugins.ContextMenuPlugin.ShezhiBianduiLiebiaoXinxi(this.Plugins.BianduiLiebiao.IsShowing, this.Plugins.BianduiLiebiao.Weizhi);

            //switch (result)
            //{

            //    case UndoneWorkKind.ContextMenu:
            //        this.HandleContextMenuResult(this.Plugins.ContextMenuPlugin.Result);
            //        this.gengxinyoucelan();
            //        break;
            //}

            switch (result)
            {
                case ContextMenuResult.Architecture_Detail:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.GetGameObjectList(), null, "", "");
                    break;

                case ContextMenuResult.Architecture_Persons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.GetAllPersons(), null, "", "");
                    break;

                case ContextMenuResult.Architecture_Militaries:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.Militaries.GetList(), null, "", "");
                    break;

                case ContextMenuResult.Architecture_NoFactionPersons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.NoFactionPersons.GetList(), null, "在野人物", "");
                    break;

                case ContextMenuResult.Architecture_Facilities:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Facility, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.Facilities.GetList(), null, "", "");
                    break;

                case ContextMenuResult.Architecture_Captive:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.Browse, true, true, false, false, this.CurrentArchitecture.Captives.GetList(), null, "", "");
                    break;

                case ContextMenuResult.Architecture_Treasure:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.Browse, true, true, false, false, this.CurrentArchitecture.GetAllTreasureInArchitecture(), null, "", "");
                    break;
                //case ContextMenuResult.Architecture_xiangxixinxi:
                //    break;
                case ContextMenuResult.Architecture_Princesses:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.Feiziliebiao, null, "", "");
                    break;
                case ContextMenuResult.Architecture_Informations:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Information, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.Informations, null, "", "");
                    break;
                case ContextMenuResult.Architecture_LandLink:
                    this.mapEdited = true;
                    function5 = delegate
                    {
                        this.screenManager.FrameFunction_Architecture_SelectLandLink();
                    };
                    /*
                    this.CurrentArchitecture.ArchitectureListWithoutSelf().ClearSelected();
                    this.CurrentArchitecture.ArchitectureListWithoutSelf().SetSelected(this.CurrentArchitecture.AILandLinks);
                    */
                    this.SetTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.SelectLandLink, true, true, true, true, this.CurrentArchitecture.ArchitectureListWithoutSelf(), this.CurrentArchitecture.AILandLinks, "陆上连接", "");

                    this.ShowMapViewSelector(true, this.CurrentArchitecture.ArchitectureListWithoutSelf(), function5, MapViewSelectorKind.建筑);

                    break;
                case ContextMenuResult.Architecture_WaterLink:
                    this.mapEdited = true;
                    function6 = delegate
                    {
                        this.screenManager.FrameFunction_Architecture_SelectWaterLink();
                    };
                    this.SetTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.SelectWaterLink, true, true, true, true, this.CurrentArchitecture.ArchitectureListWithoutSelf(), this.CurrentArchitecture.AIWaterLinks, "水上连接", "");
                    this.ShowMapViewSelector(true, this.CurrentArchitecture.ArchitectureListWithoutSelf(), function6, MapViewSelectorKind.建筑);

                    break;
                case ContextMenuResult.Faction_Detail:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Faction, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.GetGameObjectList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Architectures:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Architectures.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Troops:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Troops.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Persons:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Persons.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Children:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Children.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Militaries:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Militaries.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_TransferingMilitaries:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.TransferingMilitaries.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_AvailableMilitaryKinds:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.MilitaryKind, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.AvailableMilitaryKinds.GetMilitaryKindList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Captive:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.Browse, true, true, false, false, this.CurrentArchitecture.BelongedFaction.Captives.GetList(), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_SelfCaptive:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.Browse, true, true, false, false, this.CurrentArchitecture.BelongedFaction.SelfCaptives.GetList(), null, "被俘虏列表", "");
                    }
                    break;

                case ContextMenuResult.Faction_DiplomaticRelations:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.DiplomaticRelations.GetDiplomaticRelationDisplayListByFactionID(this.CurrentArchitecture.BelongedFaction.ID), null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Techniques:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowFactionTechniques(this.CurrentArchitecture.BelongedFaction, this.CurrentArchitecture);
                    }
                    break;

                case ContextMenuResult.Faction_Sections:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Section, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.Sections, null, "", "");
                    }
                    break;

                case ContextMenuResult.Faction_Treasure:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.Browse, true, true, false, false, this.CurrentArchitecture.GetAllTreasureInFaction(), null, "", "");
                    }
                    break;
                case ContextMenuResult.Faction_Informations:
                    if (this.CurrentArchitecture.BelongedFaction != null)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Information, FrameFunction.Browse, false, true, false, false, this.CurrentArchitecture.BelongedFaction.GetAllInformationList(), null, "", "");
                    }
                    break;
                case ContextMenuResult.Internal_StopWork:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.无;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, null, "停止工作", "");
                    break;

                case ContextMenuResult.Internal_zhenzai:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.赈灾;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.ZhenzaiWorkingPersons, "赈灾", "赈灾");

                    break;

                case ContextMenuResult.Internal_Agriculture:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.农业;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.AgricultureWorkingPersons, "农业", "农业");
                    break;

                case ContextMenuResult.Internal_Commerce:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.商业;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.CommerceWorkingPersons, "商业", "商业");
                    break;

                case ContextMenuResult.Internal_Technology:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.技术;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.TechnologyWorkingPersons, "技术", "技术");
                    break;

                case ContextMenuResult.Internal_Domination:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.统治;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.DominationWorkingPersons, "统治", "统治");
                    break;

                case ContextMenuResult.Internal_Morale:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.民心;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.MoraleWorkingPersons, "民心", "民心");
                    break;

                case ContextMenuResult.Internal_Endurance:
                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.耐久;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.EnduranceWorkingPersons, "耐久", "耐久");
                    break;

                case ContextMenuResult.Internal_Facility_Build:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Facility, FrameFunction.GetFacilityToBuild, false, true, true, false, this.CurrentArchitecture.GetBuildableFacilityKindList(), null, "选择设施", "");
                    break;

                case ContextMenuResult.Internal_Facility_Demolish:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Facility, FrameFunction.GetFacilityToDemolish, false, true, true, true, this.CurrentArchitecture.kechaichudesheshi(), null, "选择设施", "");
                    break;
                    
                case ContextMenuResult.Internal_Facility_StopBuilding:
                    this.CurrentArchitecture.StopBuildingFacility();
                    break;

                case ContextMenuResult.Internal_Trade_BuyFood:
                    this.Plugins.NumberInputerPlugin.SetMax(this.CurrentArchitecture.Fund);
                    this.Plugins.NumberInputerPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.NumberInputerPlugin.SetDepthOffset(-0.01f);
                    if (function == null)
                    {
                        function = delegate
                        {
                            this.CurrentArchitecture.BuyFood(this.Plugins.NumberInputerPlugin.Number);
                        };
                    }
                    this.Plugins.NumberInputerPlugin.SetEnterFunction(function);
                    this.Plugins.NumberInputerPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Internal_Trade_SellFood:
                    this.Plugins.NumberInputerPlugin.SetMax(this.CurrentArchitecture.Food);
                    this.Plugins.NumberInputerPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.NumberInputerPlugin.SetDepthOffset(-0.01f);
                    if (function2 == null)
                    {
                        function2 = delegate
                        {
                            this.CurrentArchitecture.SellFood(this.Plugins.NumberInputerPlugin.Number);
                        };
                    }
                    this.Plugins.NumberInputerPlugin.SetEnterFunction(function2);
                    this.Plugins.NumberInputerPlugin.IsShowing = true;
                    break;
                case ContextMenuResult.Internal_Expand:

                    this.screenManager.ArchitectureExpand();
                    break;

                case ContextMenuResult.Military_CampaignAuto://自动出征

                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetAutoCampaignMilitaries, false, true, true, true, this.CurrentArchitecture.GetCampaignMilitaryList(), null, "选择编队", "");
                    break;

                case ContextMenuResult.Military_Campaign:
                    if (function3 == null)
                    {
                        function3 = delegate
                        {
                            this.CurrentArchitecture = this.Plugins.CreateTroopPlugin.CreatingArchitecture as Architecture;
                            this.CurrentMilitary = this.Plugins.CreateTroopPlugin.CreatingMilitary as Military;
                            this.CurrentMilitaries = new GameObjectList();
                            this.CurrentMilitaries.Add(this.CurrentMilitary);
                            this.CurrentGameObjects = this.Plugins.CreateTroopPlugin.CreatingPersons as GameObjectList;
                            this.CurrentPerson = this.Plugins.CreateTroopPlugin.CreatingLeader as Person;
                            this.CurrentNumber = this.Plugins.CreateTroopPlugin.CreatingFood;
                            this.Currentzijin = this.Plugins.CreateTroopPlugin.Creatingzijin;
                        };
                    }
                    this.Plugins.CreateTroopPlugin.SetCreateFunction(function3);
                    this.Plugins.CreateTroopPlugin.SetShellMilitaryKind(null);
                    this.Plugins.CreateTroopPlugin.SetArchitecture(this.CurrentArchitecture);
                    this.Plugins.CreateTroopPlugin.SetPosition(ShowPosition.Center);
                    this.Plugins.CreateTroopPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Military_Troopership:
                    if (function4 == null)
                    {
                        function4 = delegate
                        {
                            this.CurrentArchitecture = this.Plugins.CreateTroopPlugin.CreatingArchitecture as Architecture;
                            this.CurrentMilitary = this.Plugins.CreateTroopPlugin.CreatingMilitary as Military;
                            this.CurrentGameObjects = this.Plugins.CreateTroopPlugin.CreatingPersons as GameObjectList;
                            this.CurrentPerson = this.Plugins.CreateTroopPlugin.CreatingLeader as Person;
                            this.CurrentNumber = this.Plugins.CreateTroopPlugin.CreatingFood;
                            this.Currentzijin = this.Plugins.CreateTroopPlugin.Creatingzijin;
                        };
                    }
                    this.Plugins.CreateTroopPlugin.SetCreateFunction(function4);
                    this.Plugins.CreateTroopPlugin.SetShellMilitaryKind(Session.Current.Scenario.GameCommonData.AllMilitaryKinds.GetMilitaryKind(28));
                    this.Plugins.CreateTroopPlugin.SetArchitecture(this.CurrentArchitecture);
                    this.Plugins.CreateTroopPlugin.SetPosition(ShowPosition.Center);
                    this.Plugins.CreateTroopPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Military_Training:
                    //this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetTrainingMilitary, false, true, true, false, this.CurrentArchitecture.GetTrainingMilitaryList(), null, "选择编队", "");

                    this.screenManager.CurrentArchitectureWorkKind = ArchitectureWorkKind.训练 ;
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.Architecture_WorkingList, true, true, true, true, this.CurrentArchitecture.Persons, this.CurrentArchitecture.TrainingWorkingPersons , "训练", "训练");


                    break;

                case ContextMenuResult.Military_Transfer://运输编队
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetTransferMilitary, false, true, true, true, this.CurrentArchitecture.movableMilitaries, null, "选择编队", "");
                    break;


                case ContextMenuResult.Military_New:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.MilitaryKind, FrameFunction.GetNewMilitaryKind, false, true, true, false, this.CurrentArchitecture.GetNewMilitaryKindList(), null, "选择兵种", "");
                    break;

                case ContextMenuResult.Military_Recruitment:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetRecruitmentMilitary, false, true, true, false, this.CurrentArchitecture.GetRecruitmentMilitaryList(), null, "选择编队", "");
                    break;

                case ContextMenuResult.Military_Merge:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetMergeMilitary, false, true, true, false, this.CurrentArchitecture.GetMergeMilitaryList(), null, "选择编队", "");
                    break;

                case ContextMenuResult.Military_Disband:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetBeDisbandedMilitaries, false, true, true, true, this.CurrentArchitecture.Militaries, null, "解散编队", "");
                    break;

                case ContextMenuResult.Military_LevelUp:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.GetLevelUpMilitaries, false, true, true, false, this.CurrentArchitecture.GetLevelUpMilitaryList(), null, "选择编队", "");
                    break;

                case ContextMenuResult.Routeway_Design:  //粮道手动设计
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.ArchitectureRoutewayStartPoint));
                    break;

                case ContextMenuResult.Routeway_PointShortestNormal:
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.RoutewayPointShortestNormal));
                    break;

                case ContextMenuResult.Routeway_PointShortestNoWater:
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.RoutewayPointShortestNoWater));
                    break;

                case ContextMenuResult.Routeway_ArchitectureShortestNormal:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.SimpleArchitecture, FrameFunction.GetShortestRouteway, false, true, true, true, this.CurrentArchitecture.GetAILinks(2), null, "粮道", "");
                    break;

                case ContextMenuResult.Routeway_ArchitectureShortestNoWater:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.SimpleArchitecture, FrameFunction.GetShortestNoWaterRouteway, false, true, true, true, this.CurrentArchitecture.GetAILinks(2), null, "粮道", "");
                    break;

                case ContextMenuResult.Routeway_CloseAll:
                    this.CurrentArchitecture.CloseAllRouteways();
                    break;

                case ContextMenuResult.Routeway_DemolishAll:
                    this.CurrentArchitecture.DemolishAllRouteways();
                    break;
                    /*
                case ContextMenuResult.Transport_Resource:
                    this.Plugins.TransportDialogPlugin.SetSourceArchiecture(this.CurrentArchitecture);
                    this.Plugins.TransportDialogPlugin.SetKind(TransportKind.Resource);
                    this.Plugins.TransportDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.TransportDialogPlugin.IsShowing = true;
                    break;
                    */
                    
                case ContextMenuResult.Transport_Fund:
                    this.Plugins.TransportDialogPlugin.SetSourceArchiecture(this.CurrentArchitecture);
                    this.Plugins.TransportDialogPlugin.SetKind(TransportKind.Fund);
                    this.Plugins.TransportDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.TransportDialogPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Transport_Food:
                    this.Plugins.TransportDialogPlugin.SetSourceArchiecture(this.CurrentArchitecture);
                    this.Plugins.TransportDialogPlugin.SetKind(TransportKind.Food);
                    this.Plugins.TransportDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.TransportDialogPlugin.IsShowing = true;
                    break;
                    

                case ContextMenuResult.Person_Transfer:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.PersonTransfer, false, true, true, true, this.CurrentArchitecture.MovablePersons, null, "调动", "");
                    break;

                case ContextMenuResult.Person_Convene:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.PersonConvene, false, true, true, true, this.CurrentArchitecture.GetPersonConveneList(), null, "召集", "");
                    break;

                case ContextMenuResult.Person_AutoHire:
                    this.CurrentArchitecture.AutoHiring = !this.CurrentArchitecture.AutoHiring;
                    break;

                case ContextMenuResult.Person_Appointment_AppointMayor: //任命县令
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.AppointMayor, false, true, true, false, this.CurrentArchitecture.MayorCandicate, null, "任命县令", "");
                    break;

                case ContextMenuResult.Person_Appointment_RecallMayor: //罢免县令
                    this.CurrentArchitecture.RecallMayor();
                    break;               
                case ContextMenuResult.Person_Appointment_AppointOfficer://手动封官
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetAppointPerson, false, true, true, false, this.CurrentArchitecture.Kerenmingdeguanyuan, null, "册封", "");
                    break;

                case ContextMenuResult.Person_Appointment_RecallOfficer://免除职位
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetRecallablePerson, false, true, true, false, this.CurrentArchitecture.RecallableOfficer, null, "罢免", "");
                    break;

                case ContextMenuResult.Person_Hire:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.PersonManualHire, false, true, true, false, this.CurrentArchitecture.NoFactionPersons, null, "录用", "");

                    //this.CurrentArchitecture.shoudongluyong();
                    break;

                case ContextMenuResult.Person_Convince:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.ConvincePersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetConvinceSourcePerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "说服", "说服");
                    break;

                case ContextMenuResult.Person_Reward:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.RewardPersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetRewardPerson, false, true, true, true, this.CurrentArchitecture.GetRewardPersons(), null, "褒奖", "Personal");
                    break;

                case ContextMenuResult.Person_Redeem:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.GetRedeemCaptive, false, true, true, false, this.CurrentArchitecture.GetRedeemCaptiveList(), null, "赎回俘虏", "");
                    break;

                case ContextMenuResult.Person_Study_Skill:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetStudySkillPerson, false, true, true, true, this.CurrentArchitecture.GetPersonStudySkillList(), null, "研习", "");
                    break;

                case ContextMenuResult.Person_Study_Title:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetStudyTitlePerson, false, true, true, false, this.CurrentArchitecture.GetPersonStudyTitleList(), null, "研习", "");
                    break;

                case ContextMenuResult.Person_Study_Stunt:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.GetStudyStuntPerson, false, true, true, false, this.CurrentArchitecture.GetPersonStudyStuntList(), null, "研习", "");
                    break;

                case ContextMenuResult.RoutewayEdit:  //编辑粮道
                    this.Plugins.RoutewayEditorPlugin.SetRouteway(this.CurrentRouteway);
                    this.Plugins.RoutewayEditorPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.RoutewayShowArea:
                    this.CurrentRouteway.ShowArea = !this.CurrentRouteway.ShowArea;
                    break;

                case ContextMenuResult.RoutewayBuild:
                    this.CurrentRouteway.Build();
                    break;

                case ContextMenuResult.RoutewayClose:
                    this.CurrentRouteway.CloseAt(this.position);
                    break;

                case ContextMenuResult.RoutewayDemolish:
                    this.TryToDemolishRouteway();
                    break;

                case ContextMenuResult.Tactics_Information:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.InformationKind, FrameFunction.GetInformationKind, false, true, true, false, Session.Current.Scenario.GameCommonData.AllInformationKinds.GetAvailList(this.CurrentArchitecture), null, "情报种类", "");
                    break;

                case ContextMenuResult.Tactics_StopInformation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Information, FrameFunction.GetInformationToStop, false, true, true, true, this.CurrentArchitecture.Informations, null, "停止情报", "情报");
                    break;
                    /*
                case ContextMenuResult.Tactics_Spy:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.SpyPersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetSpyPerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "间谍", "间谍");
                    break;
                    */
                case ContextMenuResult.Tactics_Destroy:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.DestroyPersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetDestroyPerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "破坏", "破坏");
                    break;

                case ContextMenuResult.Tactics_Instigate:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.InstigatePersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetInstigatePerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "煽动", "煽动");
                    break;

                case ContextMenuResult.Tactics_Gossip:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.GossipPersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetGossipPerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "流言", "流言");
                    break;

                case ContextMenuResult.Tactics_Assassinate:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetAssassinatePerson, false, true, true, false, this.CurrentArchitecture.Persons, null, "暗杀", "暗杀");
                    break;

                case ContextMenuResult.Tactics_Search:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetSearchPerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "搜索", "搜索");
                    break;

                case ContextMenuResult.Tactics_JailBreak:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.JailBreakPersonMaxCount);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Work, FrameFunction.GetJailBreakPerson, false, true, true, true, this.CurrentArchitecture.Persons, null, "劫狱", "劫狱");
                    break;

                case ContextMenuResult.Monarch_officePosition_jingongzijin:
                    this.Plugins.TransportDialogPlugin.SetSourceArchiecture(this.CurrentArchitecture);
                    this.Plugins.TransportDialogPlugin.SetKind(TransportKind.EmperorFund);
                    this.Plugins.TransportDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.TransportDialogPlugin.SetGameRecord(this.Plugins.GameRecordPlugin);
                    this.Plugins.TransportDialogPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Monarch_officePosition_jingongliangcao:
                    this.Plugins.TransportDialogPlugin.SetSourceArchiecture(this.CurrentArchitecture);
                    this.Plugins.TransportDialogPlugin.SetKind(TransportKind.EmperorFood);
                    this.Plugins.TransportDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.TransportDialogPlugin.SetGameRecord(this.Plugins.GameRecordPlugin);
                    this.Plugins.TransportDialogPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Monarch_MakeMarriage:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.SelectMarryablePerson, false, true, true, false, this.CurrentArchitecture.makeMarryablePersons(), null, "赐婚", "");
                    break;

                case ContextMenuResult.Monarch_MakeMarriage2:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.SelectMarryablePerson2, false, true, true, false, this.CurrentArchitecture.MakeMarryablePersons2(), null, "纳妾", "");
                    break;

                case ContextMenuResult.Monarch_TrainChildren:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.SelectTrainableChildren, false, true, true, true, this.CurrentArchitecture.BelongedFaction.Leader.TrainableChildren, null, "子女培育", "");
                    break;

                case ContextMenuResult.Monarch_ChangeCapital:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.GetNewCapital, false, true, true, false, this.CurrentArchitecture.GetChangeCapitalArchitectureList(), null, "迁都", "");
                    break;
                case ContextMenuResult.Monarch_SelectPrince :
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.SelectPrince, false, true, true, false, this.CurrentArchitecture.BelongedFaction.Leader.ChildrenCanBeSelectedAsPrince(), null, "立储", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_QuanXiangDiplomaticRelation: //劝降
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetQuanXiangDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetQuanXiangDiplomaticRelationList() , null, "劝降", "");
                    break;

                case ContextMenuResult.Monarch_Diplomatic_GeDiDiplomaticRelation: //割地
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetGeDiDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetGeDiDiplomaticRelationList(), null, "割地", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_EnhanceDiplomaticRelation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetEnhanceDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetEnhanceDiplomaticRelationList(), null, "亲善", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_AllyDiplomaticRelation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetAllyDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetAllyDiplomaticRelationList(), null, "结盟", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_ResetDiplomaticRelation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetFriendlyDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetResetDiplomaticRelationList(), null, "解盟", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_TruceDiplomaticRelation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetTruceDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetTruceDiplomaticRelationList(), null, "停战", "");
                    break;
                case ContextMenuResult.Monarch_Diplomatic_DenounceDiplomaticRelation:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.DiplomaticRelation, FrameFunction.GetDenounceDiplomaticRelation, false, true, true, false, this.CurrentArchitecture.GetDenounceDiplomaticRelationList(), null, "声讨", "");
                    break;

                case ContextMenuResult.Monarch_Techniques:
                    this.ShowFactionTechniques(this.CurrentArchitecture.BelongedFaction, this.CurrentArchitecture);
                    break;
                case ContextMenuResult.Monarch_KillRelease_ReleaseSelfPerson:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.ReleaseSelfPerson, false, true, true, false, this.CurrentArchitecture.CanKilledPersons(), null, "流放下属", "");
                    break;
                case ContextMenuResult.Monarch_KillRelease_ReleaseCaptive:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.GetReleaseCaptive, false, true, true, true, this.CurrentArchitecture.BelongedFaction.Captives, null, "释放俘虏", "");
                    break;

                case ContextMenuResult.Monarch_KillRelease_MoveCaptive: //移动俘虏
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.MoveCaptive, false, true, true, true, this.CurrentArchitecture.Captives, null, "转移俘虏", "");
                    break;

                case ContextMenuResult.Monarch_KillRelease_KillPerson:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.KillPerson, false, true, true,false , this.CurrentArchitecture.CanKilledPersons(), null, "处斩下属", "");
                    break;

                case ContextMenuResult.Monarch_KillRelease_KillCaptive:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.KillCaptive, false, true, true, false, this.CurrentArchitecture.BelongedFaction.Captives, null, "处斩俘虏", "");
                    break;
                    /*
                case ContextMenuResult.Monarch_ZhaoXianBang_AutoCreatePerson: //招贤榜
                    this.CurrentArchitecture.AutoCreatePerson();
                    break;
                    */
                case ContextMenuResult.Monarch_ZhaoXianBang_GenerateOfficer:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.PersonGeneratorType, FrameFunction.GetOfficerType, false, true, true, false, this.CurrentArchitecture.AvailGeneratorTypeList(), null, "武将类型", "");
                    break;
                case ContextMenuResult.Monarch_ZhaoXianBang_ZhiBao://制作宝物
                    //this.CurrentArchitecture.DoZhiBao();
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.PersonGeneratorType, FrameFunction.GetZhiBao, false, true, true, false, this.CurrentArchitecture.AvailGeneratorTypeList(), null, "制作宝物", "");
                    break;
                /*
            case ContextMenuResult.Monarch_ZhaoXianBang_DengYong: //登用
                this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.DengYong, false, true, true, false, this.CurrentArchitecture.NoFactionOfficers, null, "登用", "");
                break;
                */
                case ContextMenuResult.Monarch_OffensiveLevel:
                    this.ShowOffensiveLevel();
                    break;

                case ContextMenuResult.Monarch_ZhaoXianBang_DismissOfficer: //遣散
                    this.ShowOfficerCleanup();
                    break;
                    

                case ContextMenuResult.Monarch_hougongTop_nafei:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.xuanzemeinv, true, true, true, false, this.CurrentArchitecture.nvxingwujiang(), null, "纳妃", "");

                    break;
                case ContextMenuResult.Monarch_hougongTop_hougong:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.chongxingmeinv, true, true, true, false, this.CurrentArchitecture.meifaxianhuaiyundefeiziliebiao(), null, "后宫", "");

                    break;

                case ContextMenuResult.Monarch_hougongTop_moveFeizi:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.MoveFeizi, false, true, true, false, this.CurrentArchitecture.movableFeizis, null, "移动妃子", "");
                    break;

                case ContextMenuResult.Monarch_hougongTop_releaseFeizi:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.ReleaseFeizi, false, true, true, true, this.CurrentArchitecture.ReleasableFeizis, null, "释放妃子", "");
                    break;

                case ContextMenuResult.Monarch_Refuse:
                    this.CurrentArchitecture.BelongedFaction.AutoRefuse = !this.CurrentArchitecture.BelongedFaction.AutoRefuse;
                    break;

                case ContextMenuResult.Monarch_Treasure_Confiscate:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.GetConfiscateTreasure, false, true, true, false, this.CurrentArchitecture.BelongedFaction.AllTreasuresExceptLeader, null, "", "");
                    break;

                case ContextMenuResult.Monarch_Treasure_Award:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.GetAwardTreasure, false, true, true, false, this.CurrentArchitecture.GetTreasureListOfLeader(), null, "", "");
                    break;
                case ContextMenuResult.Monarch_Treasure_Sell:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.GetSellTreasure, false, true, true, true, this.CurrentArchitecture.GetTreasureListOfLeader(), null, "卖宝", "");
                    break;
                case ContextMenuResult.Monarch_officePosition_SelfBecomeEmperor:
                    this.CurrentArchitecture.BelongedFaction.SelfBecomeEmperor();
                    break;
                case ContextMenuResult.Monarch_officePosition_BecomeEmperorLegally:
                    this.CurrentArchitecture.BelongedFaction.BecomeEmperorLegally();
                    break;


                case ContextMenuResult.Section_New:
                    this.Plugins.MarshalSectionDialogPlugin.SetFaction(this.CurrentArchitecture.BelongedFaction);
                    this.Plugins.MarshalSectionDialogPlugin.SetSection(null);
                    this.Plugins.MarshalSectionDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.MarshalSectionDialogPlugin.IsShowing = true;
                    
                    break;

                case ContextMenuResult.Section_Regroup:
                    this.Plugins.MarshalSectionDialogPlugin.SetFaction(this.CurrentArchitecture.BelongedFaction);
                    this.Plugins.MarshalSectionDialogPlugin.SetSection(this.CurrentArchitecture.BelongedSection);
                    this.Plugins.MarshalSectionDialogPlugin.SetMapPosition(ShowPosition.Center);
                    this.Plugins.MarshalSectionDialogPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.Section_Disband:
                    this.Plugins.TabListPlugin.SetSelectedItemMaxCount(this.CurrentArchitecture.BelongedFaction.SectionCount - 1);
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Section, FrameFunction.GetSectionToDemolish, false, true, true, true, this.CurrentArchitecture.BelongedFaction.Sections, null, "", "");
                    break;


                case ContextMenuResult.Internal_AutoWorking:
                    this.CurrentArchitecture.AutoWorking = !this.CurrentArchitecture.AutoWorking;
                    if (this.CurrentArchitecture.AutoWorking)
                    {
                        this.CurrentArchitecture.PlayerAIWork();
                    }
                    break;

                case ContextMenuResult.Military_AutoRecruiting:
                    this.CurrentArchitecture.AutoRecruiting = !this.CurrentArchitecture.AutoRecruiting;
                    if (this.CurrentArchitecture.AutoRecruiting)
                    {
                        this.CurrentArchitecture.PlayerAIRecruit();
                    }
                    else if (this.CurrentArchitecture.AutoWorking)
                    {
                        this.CurrentArchitecture.PlayerAIWork();
                    }
                    break;

                case ContextMenuResult.Tactics_AutoSearching:
                    this.CurrentArchitecture.AutoSearching = !this.CurrentArchitecture.AutoSearching;
                    if (this.CurrentArchitecture.AutoSearching)
                    {
                        this.CurrentArchitecture.PlayerAISearch();
                    }
                    break;
                    /*
                case ContextMenuResult .Monarch_ZhaoXianBang_AutoZhaoXian:
                    this.CurrentArchitecture.AutoZhaoXian = !this.CurrentArchitecture.AutoZhaoXian;
                    if (this.CurrentArchitecture.AutoZhaoXian)
                    {
                        this.CurrentArchitecture.PlayAIZhaoXian();
                    }
                    break;
                    */
                case ContextMenuResult.AllEnter:
                    this.CurrentArchitecture.AllEnter();
                    //this.Plugins.AirViewPlugin.ReloadTroopView();
                    Session.Current.Scenario.ClearPersonStatusCache();
                    break;

                case ContextMenuResult.DateGo_1Day:
                    this.DateGo(1);
                    break;

                case ContextMenuResult.DateGo_2Days:
                    this.DateGo(2);
                    break;

                case ContextMenuResult.DateGo_5Days:
                    this.DateGo(5);
                    break;

                case ContextMenuResult.DateGo_10Days:
                    this.DateGo(10);
                    break;

                case ContextMenuResult.DateGo_30Days:
                    this.DateGo(30);
                    break;

                case ContextMenuResult.Jump_Architecture:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.Jump, false, true, false, false, Session.Current.Scenario.CurrentPlayer.Architectures, null, "跳转", "");

                    break;

                case ContextMenuResult.Jump_Troop:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Jump, false, true, false, false, Session.Current.Scenario.CurrentPlayer.Troops, null, "跳转", "");
                    break;

                case ContextMenuResult.Jump_Person:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Jump, false, true, false, false, Session.Current.Scenario.CurrentPlayer.Persons, null, "跳转", "");
                    break;

                case ContextMenuResult.Switch_Smog:
                    Setting.Current.GlobalVariables.DrawMapVeil = !Setting.Current.GlobalVariables.DrawMapVeil;
                    break;

                case ContextMenuResult.Switch_StopOnAttack:
                    Setting.Current.GlobalVariables.StopToControlOnAttack = !Setting.Current.GlobalVariables.StopToControlOnAttack;
                    break;

                case ContextMenuResult.Switch_TroopTitle:
                    this.Plugins.TroopTitlePlugin.IsShowing = !this.Plugins.TroopTitlePlugin.IsShowing;
                    break;

                case ContextMenuResult.Switch_Music:
                    Session.GlobalVariables.PlayMusic = !Session.GlobalVariables.PlayMusic;
                    if (Session.GlobalVariables.PlayMusic)
                    {
                        this.Date_OnSeasonChange(Session.Current.Scenario.Date.Season);
                    }
                    else
                    {
                        Session.StopSong();
                        //this.StopMusic();
                    }
                    break;

                case ContextMenuResult.Switch_NormalSound:
                    Setting.Current.GlobalVariables.PlayNormalSound = !Setting.Current.GlobalVariables.PlayNormalSound;
                    break;

                case ContextMenuResult.Switch_BattleSound:
                    Setting.Current.GlobalVariables.PlayBattleSound = !Setting.Current.GlobalVariables.PlayBattleSound;
                    break;

                case ContextMenuResult.Switch_TroopVoice:
                    Setting.Current.GlobalVariables.TroopVoice = !Setting.Current.GlobalVariables.TroopVoice;
                    break;

                case ContextMenuResult.Switch_TroopAnimation:
                    Setting.Current.GlobalVariables.DrawTroopAnimation = !Setting.Current.GlobalVariables.DrawTroopAnimation;
                    break;

                case ContextMenuResult.Switch_FullScreen:
                    this.ToggleFullScreen();
                    break;

                case ContextMenuResult.Switch_SkyEyeSimpleNotification:
                    Session.GlobalVariables.SkyEyeSimpleNotification = !Session.GlobalVariables.SkyEyeSimpleNotification;
                    //if (Session.GlobalVariables.SkyEyeSimpleNotification) {
                    //    Session.GlobalVariables.SkyEye = true;
                    //}
                    break;

                case ContextMenuResult.Switch_SkyEye:
                    Session.GlobalVariables.SkyEye = !Session.GlobalVariables.SkyEye;
                    //if (!Session.GlobalVariables.SkyEye)
                    //{
                    //    Session.GlobalVariables.SkyEyeSimpleNotification = false;
                    //}
                    break;

                case ContextMenuResult.Switch_MultipleResource:
                    Session.GlobalVariables.MultipleResource = !Session.GlobalVariables.MultipleResource;
                    break;

                case ContextMenuResult.Information_AllSkills:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Skill, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllSkills.GetSkillList(), null, "", "");
                    break;

                case ContextMenuResult.Information_AllTitles:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Title, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllTitles.GetTitleList(), null, "", "");
                    break;

                case ContextMenuResult.Information_AllMilitaryKinds:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.MilitaryKind, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllMilitaryKinds.GetMilitaryKindList(), null, "", "");
                    break;

                case ContextMenuResult.Information_AllStunts:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Stunt, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllStunts.GetStuntList(), null, "", "");
                    break;

                case ContextMenuResult.Information_AllFactions:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Faction, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Factions, null, "", "");
                    break;

                case ContextMenuResult.Information_AllArchitectures:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Architecture, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Architectures, null, "", "");
                    break;

                case ContextMenuResult.Information_AllTroops:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Troops, null, "", "");
                    break;

                case ContextMenuResult.Information_AllPersons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.AvailablePersons, null, "", "");
                    break;

                case ContextMenuResult.Information_AllDeadPersons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.DeadPersons, null, "", "");
                    break;

                case ContextMenuResult.Information_AllMilitaries:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Militaries, null, "", "");
                    break;

                case ContextMenuResult.Information_AllFacilities:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Facility, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllFacilityKinds.GetFacilityKindList(), null, "设施种类", "");
                    break;

                case ContextMenuResult.Information_AllTerrainDetails:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.TerrainDetail, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.AllTerrainDetails.GetTerrainDetailList(), null, "", "");
                    break;

                case ContextMenuResult.Information_AllSections:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Section, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Sections, null, "", "");
                    break;

                case ContextMenuResult.Information_AllRegions:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Region, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Regions, null, "", "");
                    break;

                case ContextMenuResult.Information_AllStates:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.State, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.States, null, "", "");
                    break;

                case ContextMenuResult.Information_AllTreasures:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.Treasures, null, "", "");
                    break;

                case ContextMenuResult.Information_AllGuanjues:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Guanjue, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.GameCommonData.suoyouguanjuezhonglei.Getguanjuedezhongleiliebiao(), null, "", "");
                    break;

                case ContextMenuResult.Load:
                    this.LoadGame();
                    break;

                case ContextMenuResult.Save:
                    this.SaveGame();
                    break;

                case ContextMenuResult.System:
                    this.Plugins.GameSystemPlugin.ShowOptionDialog(ShowPosition.Center);
                    break;

                case ContextMenuResult.TroopMove:
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.TroopDestination));
                    break;

                case ContextMenuResult.TroopTarget:
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.TroopTarget));
                    break;

                case ContextMenuResult.TroopCombatMethod_Cancel:
                    this.CurrentTroop.CurrentCombatMethod = null;
                    this.CurrentTroop.CurrentStratagem = null;
                    this.CurrentTroop.AutoCombatMethodID = -1;
                    this.CurrentTroop.TroopStatus = TroopStatus.一般;//this.CurrentTroop.Operated = false;
                    this.CurrentTroop.SelectedMove = false;
                    this.CurrentTroop.SelectedAttack = false;
                    this.CurrentTroop.StepNotFinished = true;
                    break;

                case ContextMenuResult.TroopCombatMethod:
                    this.SetTroopCombatMethod(this.Plugins.ContextMenuPlugin.CurrentParamID);
                    break;
                case ContextMenuResult.TroopAutoCombatMethod:
                    //this.SetTroopCombatMethod(this.Plugins.ContextMenuPlugin.CurrentParamID);
                    this.CurrentTroop.AutoCombatMethodID = this.Plugins.ContextMenuPlugin.CurrentParamID;
                   
                    break;
                case ContextMenuResult.TroopConfig_TroopChallengeCommand:
                    this.CurrentTroop.troopChallengeCommand = !this.CurrentTroop.troopChallengeCommand;
                    break;

                case ContextMenuResult.TroopStunt:
                    this.SetTroopStunt(this.Plugins.ContextMenuPlugin.CurrentParamID);
                    break;

                case ContextMenuResult.TroopStratagem_Cancel:
                    this.CurrentTroop.CurrentStratagem = null;
                    if (this.CurrentTroop.Status == TroopStatus.埋伏)
                    {
                        this.CurrentTroop.EndAmbush();
                    }
                    break;
                //case ContextMenuResult.TroopChallengeCommand_Cancel:
                //    this.CurrentTroop.troopChallengeCommand = false;
                //    break;

                case ContextMenuResult.TroopStratagem_0:  //攻心
                    this.SetTroopStratagem(0);
                    break;

                case ContextMenuResult.TroopStratagem_1:  //扰乱
                    this.SetTroopStratagem(1);
                    break;

                case ContextMenuResult.TroopStratagem_2: //侦查
                    this.SetTroopStratagem(2);
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.TroopInvestigatePosition));
                    break;

                case ContextMenuResult.TroopStratagem_3:  //埋伏
                    this.SetTroopStratagem(3);
                    this.CurrentTroop.Operated = true;
                    break;

                case ContextMenuResult.TroopStratagem_4:  //火攻
                    this.SetTroopStratagem(4);
                    break;

                case ContextMenuResult.TroopStratagem_5:  //镇静
                    this.SetTroopStratagem(5);
                    break;

                case ContextMenuResult.TroopStratagem_6:  //灭火
                    this.SetTroopStratagem(6);
                    this.CurrentTroop.SelfCastPosition = this.CurrentTroop.Position;
                    break;

                case ContextMenuResult.TroopStratagem_7:  //鼓舞
                    this.SetTroopStratagem(7);
                    break;

                case ContextMenuResult.TroopStratagem_8:  //点火
                    this.SetTroopStratagem(8);
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.TroopSetFirePosition));
                    break;

                case ContextMenuResult.TroopStratagem_9:  //医治
                    this.SetTroopStratagem(9);
                    break;

                case ContextMenuResult.TroopStratagem_10: 
                    this.SetTroopStratagem(10);
                    break;

                case ContextMenuResult.TroopStratagem_11: 
                    this.SetTroopStratagem(11);
                    break;

                case ContextMenuResult.TroopStratagem_12:
                    this.SetTroopStratagem(12);
                    break;

                case ContextMenuResult.TroopStratagem_13:
                    this.SetTroopStratagem(13);
                    break;
                case ContextMenuResult.TroopStratagem_14:
                    this.SetTroopStratagem(14);
                    break;

                case ContextMenuResult.TroopStratagem_15:
                    this.SetTroopStratagem(15);
                    break;
                case ContextMenuResult.TroopStratagem_16:
                    this.SetTroopStratagem(16);
                    break;

                case ContextMenuResult.TroopStratagem_17:
                    this.SetTroopStratagem(17);
                    break;
                case ContextMenuResult.TroopStratagem_18:
                    this.SetTroopStratagem(18);
                    break;

                case ContextMenuResult.TroopStratagem_19:
                    this.SetTroopStratagem(19);
                    break;

                case ContextMenuResult.TroopEnter:
                    this.PushUndoneWork(new UndoneWorkItem(UndoneWorkKind.Selecting, SelectingUndoneWorkKind.Trooprucheng));
                    break;

                case ContextMenuResult.TroopMorph:
                    this.CurrentTroop.Morph();
                    break;

                case ContextMenuResult.TroopOccupy:
                    this.CurrentTroop.Occupy();

                    this.CurrentTroop.RealDestination = this.CurrentTroop.Position ;
                    this.CurrentTroop.TargetTroop = null;
                    this.CurrentTroop.TargetArchitecture = Session.Current.Scenario.GetArchitectureByPosition(this.CurrentTroop.Position);

                    break;

                case ContextMenuResult.TroopAction_LevyFood:
                    this.CurrentTroop.Operated = true;
                    this.CurrentTroop.LevyFood();
                    break;

                case ContextMenuResult.TroopCutRouteway:
                    this.CurrentTroop.Leader.TextDestinationString = this.CurrentTroop.CutRoutewayDaysNeeded.ToString();
                    this.Plugins.tupianwenziPlugin.SetConfirmationDialog(this.Plugins.ConfirmationDialogPlugin, new GameDelegates.VoidFunction(this.CurrentTroop.CutRouteway), null);
                    this.Plugins.ConfirmationDialogPlugin.SetPosition(ShowPosition.Center);
                    this.Plugins.tupianwenziPlugin.SetGameObjectBranch(this.CurrentTroop.Leader, this.CurrentTroop.Leader, TextMessageKind.StartCutRouteway, "CutRouteway");
                    this.Plugins.tupianwenziPlugin.IsShowing = true;
                    break;

                case ContextMenuResult.TroopConfig_AttackDefaultKind:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.AttackDefaultKind, FrameFunction.GetAttackDefaultKind, false, true, true, false, Session.Current.Scenario.GameCommonData.AllAttackDefaultKinds, Session.Current.Scenario.GameCommonData.AllAttackDefaultKinds.GetSelectedList(this.CurrentTroop.AttackDefaultKind), "攻击默认", "");
                    break;

                case ContextMenuResult.TroopConfig_AttackTargetKind:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.AttackTargetKind, FrameFunction.GetAttackTargetKind, false, true, true, false, Session.Current.Scenario.GameCommonData.AllAttackTargetKinds, Session.Current.Scenario.GameCommonData.AllAttackTargetKinds.GetSelectedList(this.CurrentTroop.AttackTargetKind), "攻击目标", "");
                    break;

                case ContextMenuResult.TroopConfig_CastDefaultKind:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.CastDefaultKind, FrameFunction.GetCastDefaultKind, false, true, true, false, Session.Current.Scenario.GameCommonData.AllCastDefaultKinds, Session.Current.Scenario.GameCommonData.AllCastDefaultKinds.GetSelectedList(this.CurrentTroop.CastDefaultKind), "施展默认", "");
                    break;

                case ContextMenuResult.TroopConfig_CastTargetKind:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.CastTargetKind, FrameFunction.GetCastTargetKind, false, true, true, false, Session.Current.Scenario.GameCommonData.AllCastTargetKinds, Session.Current.Scenario.GameCommonData.AllCastTargetKinds.GetSelectedList(this.CurrentTroop.CastTargetKind), "施展目标", "");
                    break;

                case ContextMenuResult.TroopSetAuto:
                    this.CurrentTroop.Auto = !this.CurrentTroop.Auto;
                    if (!this.CurrentTroop.Auto)
                    {
                        this.CurrentTroop.CurrentCombatMethod = null;
                        this.CurrentTroop.CurrentStratagem = null;
                        this.CurrentTroop.TargetTroop = null;
                        this.CurrentTroop.TargetArchitecture = null;
                        this.CurrentTroop.AttackDefaultKind = TroopAttackDefaultKind.防最弱;
                        this.CurrentTroop.AttackTargetKind = TroopAttackTargetKind.遇敌;
                        this.CurrentTroop.CastDefaultKind = TroopCastDefaultKind.智最弱;
                        this.CurrentTroop.CastTargetKind = TroopCastTargetKind.可能;                       
                        break;
                    }
                    if (this.CurrentTroop.BelongedLegion != null)
                    {
                        this.CurrentTroop.BelongedLegion.ResetCoreTroop();
                        this.CurrentTroop.AI();
                    }
                    break;

                case ContextMenuResult.TroopIdle:
                    this.CurrentTroop.Operated = true;
                    this.CurrentTroop.TargetArchitecture = null;
                    this.CurrentTroop.TargetTroop = null;
                    this.CurrentTroop.AttackTargetKind = TroopAttackTargetKind.目标;
                    //this.CurrentTroop.OperationDone = true;
                    break;

                case ContextMenuResult.TroopDetail:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetGameObjectList(), null, "", "");
                    break;

                case ContextMenuResult.TroopPersons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Persons, null, "", "");
                    break;

                case ContextMenuResult.TroopMilitary:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Army.GetGameObjectList(), null, "", "");
                    break;

                case ContextMenuResult.TroopCaptive:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Captives, null, "", "");
                    break;

                case ContextMenuResult.TroopTreasure:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetTreasureList(), null, "", "");
                    break;
                case ContextMenuResult.AllTroopInfluences:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Influence, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetAllInfluencesList(), null, "", "");
                    break;

                case ContextMenuResult.TroopInfo_TroopDetail:
                    if (!Session.LargeContextMenu)
                    {
                        this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetGameObjectList(), null, "", "");
                    }
                    else
                    {
                        this.ContextMenuRightClick();
                    }
                    //this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Troop, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetGameObjectList(), null, "", "");
                    break;

                case ContextMenuResult.TroopInfo_TroopPersons:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Person, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Persons, null, "", "");
                    break;

                case ContextMenuResult.TroopInfo_TroopMilitary:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Military, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Army.GetGameObjectList(), null, "", "");
                    break;

                case ContextMenuResult.TroopInfo_TroopCaptive:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Captive, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.Captives, null, "", "");
                    break;

                case ContextMenuResult.TroopInfo_TroopTreasure:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Treasure, FrameFunction.Browse, true, true, false, false, this.CurrentTroop.GetTreasureList(), null, "", "");
                    break;

                case ContextMenuResult.Plugins:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.Plugin, FrameFunction.Browse, true, true, false, false, base.PluginList, null, "", "");
                    break;

                case ContextMenuResult.CurrentArchitectureLeftClick:
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentArchitecture);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("ArchitectureLeftClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);

                        this.bianduiLiebiaoBiaoji = "ArchitectureLeftClick";
                        this.ShowBianduiLiebiao(UndoneWorkKind.None, FrameKind.Military, FrameFunction.Browse, false, true, false, true,
                        this.CurrentArchitecture.Militaries, this.CurrentArchitecture.ZhengzaiBuchongDeBiandui(), "", "", this.CurrentArchitecture.MilitaryPopulation);
                        this.ShowArchitectureSurveyPlugin(this.CurrentArchitecture);
                    }
                    break;

                case ContextMenuResult.CurrentTroopLeftClick:
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentTroop);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("TroopLeftClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "TroopLeftClick";
                    }
                    break;

                case ContextMenuResult.CurrentArchitectureRightClick:
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentArchitecture);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("ArchitectureRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "ArchitectureRightClick";
                    }
                    break;

                case ContextMenuResult.CurrentTroopRightClick:
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentTroop);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("TroopRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "TroopRightClick";
                    }
                    break;

                case ContextMenuResult.CurrentRoutewayRightClick:
                    if (!this.Plugins.ContextMenuPlugin.IsShowing)
                    {
                        this.Plugins.ContextMenuPlugin.IsShowing = true;
                        this.Plugins.ContextMenuPlugin.SetCurrentGameObject(this.CurrentRouteway);
                        this.Plugins.ContextMenuPlugin.SetMenuKindByName("RoutewayRightClick");
                        this.Plugins.ContextMenuPlugin.Prepare(InputManager.PoX, InputManager.PoY, base.viewportSize);
                        this.bianduiLiebiaoBiaoji = "RoutewayRightClick";
                    }
                    break;
                case ContextMenuResult.YearTable_Year5:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.YearTable, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.getFactionYearTableRecentYears(Session.Current.Scenario.CurrentPlayer, 5), null, "年表", "");
                    break;
                case ContextMenuResult.YearTable_OwnFaction:
                    this.ShowTabListInFrame(UndoneWorkKind.Frame, FrameKind.YearTable, FrameFunction.Browse, false, true, false, false, Session.Current.Scenario.getOnlyFactionYearTable(Session.Current.Scenario.CurrentPlayer), null, "年表", "");
                    break;
                case ContextMenuResult.ChangeFaction:
                    this.changeFaction();
                    break;

            }
        }
        public void MoblieHandle()
        {
            this.ContextMenuRightClick();
        }
        //public void ImportSave()
        //{
        //    this.ContextMenuRightClick();
        //}
        //public void OutputSave()
        //{
        //    Platforms.Platform.Current.OutputUserFile();
        //}

    }
}
