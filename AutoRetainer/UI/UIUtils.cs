global using OverlayTextData = (System.Numerics.Vector2 Curpos, (bool Warning, string Text)[] Texts);
using AutoRetainerAPI.Configuration;
using ECommons.GameHelpers;
using ECommons.Interop;
using Lumina.Excel.Sheets;

namespace AutoRetainer.UI;

internal static class UIUtils
{
    public static void DrawSortableEnumList<T>(string id, List<T> list) where T : struct, Enum
    {
        ref var dragDrop = ref Ref<ImGuiEx.RealtimeDragDrop<T>>.Get($"dsel{id}", () => new($"dsel{id}", x => x.ToString()));
        ImGui.PushID(id);
        if(ImGui.BeginCombo("##addNew", Loc.T("Add Entries..."), ImGuiComboFlags.HeightLarge))
        {
            foreach(var x in Enum.GetValues<T>())
            {
                if(!list.Contains(x))
                {
                    if(ImGui.Selectable(OrderLabel(x), false, ImGuiSelectableFlags.DontClosePopups))
                    {
                        list.Add(x);
                    }
                }
            }
            ImGui.EndCombo();
        }
        dragDrop.Begin();
        for(var i = 0; i < list.Count; i++)
        {
            var x = list[i];
            ImGui.PushID(x.ToString());
            dragDrop.DrawButtonDummy(x, list, i);
            ImGui.SameLine();
            if(ImGuiEx.IconButton(FontAwesomeIcon.Trash))
            {
                new TickScheduler(() => list.Remove(x));
            }
            ImGui.SameLine();
            ImGuiEx.Text(OrderName(x));
            ImGui.PopID();
        }
        dragDrop.End();
        ImGui.PopID();
    }

    // Display text for the sort-order values drawn above. Outside tw it is exactly ToStringEx(); the
    // saved order list itself stays English.
    private static string OrderName<T>(T value) where T : struct, Enum => value switch
    {
        RetainersVisualOrder v => v switch
        {
            RetainersVisualOrder.Ventures => Loc.T("Ventures"),
            RetainersVisualOrder.Inventory_Slots => Loc.T("Inventory Slots"),
            RetainersVisualOrder.Region_JP => Loc.T("Region JP"),
            RetainersVisualOrder.Region_NA => Loc.T("Region NA"),
            RetainersVisualOrder.Region_EU => Loc.T("Region EU"),
            RetainersVisualOrder.Region_OC => Loc.T("Region OC"),
            RetainersVisualOrder.World => Loc.T("World"),
            RetainersVisualOrder.DataCenter => Loc.T("DataCenter"),
            RetainersVisualOrder.Name => Loc.T("Name"),
            _ => value.ToStringEx()
        },
        DeployablesVisualOrder v => v switch
        {
            DeployablesVisualOrder.Ceruleum => Loc.T("Ceruleum"),
            DeployablesVisualOrder.Repair_Kits => Loc.T("Repair Kits"),
            DeployablesVisualOrder.Inventory_Slots => Loc.T("Inventory Slots"),
            DeployablesVisualOrder.Region_JP => Loc.T("Region JP"),
            DeployablesVisualOrder.Region_NA => Loc.T("Region NA"),
            DeployablesVisualOrder.Region_EU => Loc.T("Region EU"),
            DeployablesVisualOrder.Region_OC => Loc.T("Region OC"),
            DeployablesVisualOrder.World => Loc.T("World"),
            DeployablesVisualOrder.DataCenter => Loc.T("DataCenter"),
            DeployablesVisualOrder.Name => Loc.T("Name"),
            _ => value.ToStringEx()
        },
        _ => value.ToStringEx()
    };

    // The same text for a selectable, whose text is also its ImGui ID: the English ID stays unchanged.
    private static string OrderLabel<T>(T value) where T : struct, Enum
    {
        var english = value.ToStringEx();
        var text = OrderName(value);
        return text == english ? english : text + "###" + english;
    }

    public static string ToStringEx<T>(this T obj) where T : Enum
    {
        return obj.ToString().Replace('_', ' ');
    }

    public static bool PushColIfPreferredCurrent(this OfflineCharacterData data)
    {
        var normalColor = Player.CID == data.CID ? EColor.CyanBright : ImGui.GetStyle().Colors[(int)ImGuiCol.Text];
        if(data.Preferred)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, GradientColor.Get(normalColor, ImGuiColors.ParsedGreen));
            return true;
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, normalColor);
            return true;
        }
    }

    public static void DrawSearch()
    {
        if(C.OfflineData.Any(x => x.WorkshopEnabled || x.Enabled))
        {
            if(!Utils.IsLifestreamInstalled())
            {
                Utils.DrawLifestreamWarning(Loc.T("Multi Mode"));
            }
        }
        if(!C.NoCharaSearch)
        {
            ImGuiEx.SetNextItemFullWidth();
            ImGui.InputTextWithHint("##search", Loc.T("Search characters..."), ref Ref<string>.Get("SearchChara"), 50);
        }
    }

    public static void DrawDCV(this OfflineCharacterData data)
    {
        if(data.WorldOverride != null)
        {
            ImGui.PushFont(UiBuilder.IconFont);
            ImGuiEx.Text("\uf0ac");
            ImGui.PopFont();
            if(ImGuiEx.HoveredAndClicked(Loc.T("Visiting another data center. Right click to clear this status."), ImGuiMouseButton.Right))
            {
                data.WorldOverride = null;
            }
            ImGui.SameLine();
        }
    }

    public static void DrawTeleportIcons(ulong cid)
    {
        var offlineData = C.OfflineData.FirstOrDefault(x => x.CID == cid);
        if(offlineData == null) return;
        var data = S.LifestreamIPC.GetHousePathData(cid);
        if(offlineData.GetAllowFcTeleportForSubs() || offlineData.GetAllowFcTeleportForRetainers())
        {
            string error = null;
            if(data.FC == null)
            {
                error = Loc.T("Free company house is not registered in Lifestream");
            }
            else if(data.FC.PathToEntrance.Count == 0)
            {
                error = Loc.T("Free company house is registered in Lifestream but path to entrance is not set");
            }
            ImGui.PushFont(UiBuilder.IconFont);
            ImGuiEx.Text(error == null ? null : ImGuiColors.DalamudGrey3, "\uf1ad");
            ImGui.PopFont();
            ImGuiEx.Tooltip(error ?? Loc.F("Free company house is registered in Lifestream and path is set. You will be teleported to Free company house for resending Deployables. If enabled, you will be teleported to Free company house for resending retainers as well.\nAddress: {0}, ward {1}, plot {2}", Svc.Data.GetExcelSheet<Aetheryte>().GetRowOrDefault((uint)data.FC.ResidentialDistrict)?.Territory.Value.PlaceNameRegion.Value.Name, data.FC.Ward + 1, data.FC.Plot + 1));
            ImGui.SameLine(0, 3);
        }
        if(offlineData.GetAllowPrivateTeleportForRetainers())
        {
            string error = null;
            if(data.Private == null)
            {
                error = Loc.T("Private house is not registered in Lifestream.");
            }
            else if(data.Private.PathToEntrance.Count == 0)
            {
                error = Loc.T("Private house is registered in Lifestream but path to entrance is not set.");
            }
            ImGui.PushFont(UiBuilder.IconFont);
            ImGuiEx.Text(error == null ? null : ImGuiColors.DalamudGrey3, "\ue1b0");
            ImGui.PopFont();
            ImGuiEx.Tooltip(error ?? Loc.F("Private house is registered in Lifestream and path is set. You will be teleported to Private house for resending Retainers.\nAddress: {0}, ward {1}, plot {2}", Svc.Data.GetExcelSheet<Aetheryte>().GetRowOrDefault((uint)data.Private.ResidentialDistrict)?.Territory.Value.PlaceNameRegion.Value.Name, data.Private.Ward + 1, data.Private.Plot + 1));
            ImGui.SameLine(0, 3);
        }
        if(offlineData.GetAllowSharedTeleportForRetainers())
        {
            string error = null;
            var black = false;
            var sharedData = S.LifestreamIPC.GetSharedHousePathData();
            if(Player.CID == offlineData.CID && Player.IsInHomeWorld)
            {
                if(sharedData == null)
                {
                    error = Loc.T("Shared estate is not registered in Lifestream.");
                }
                else if(sharedData.PathToEntrance.Count == 0)
                {
                    error = Loc.T("Shared estate is registered in Lifestream but path to entrance is not set.");
                }
            }
            else
            {
                error = Loc.T("Can only display shared estate information while player is logged in");
                black = true;
            }
            ImGui.PushFont(UiBuilder.IconFont);
            ImGuiEx.Text(error == null ? null : black?ImGuiColors.DalamudGrey2:ImGuiColors.DalamudGrey3, black ? "\ue4fe" : "\uf004");
            ImGui.PopFont();
            ImGuiEx.Tooltip(error ?? Loc.F("Shared estate is registered in Lifestream and path is set. You will be teleported to Shared estate for resending Retainers.\nAddress: {0}, ward {1}, plot {2}", Svc.Data.GetExcelSheet<Aetheryte>().GetRowOrDefault((uint)sharedData.ResidentialDistrict)?.Territory.Value.PlaceNameRegion.Value.Name, sharedData.Ward + 1, sharedData.Plot + 1));
            ImGui.SameLine(0, 3);
        }
    }

    public static void DrawOverlayTexts(List<OverlayTextData> overlayTexts, ref float statusTextWidth)
    {
        if(overlayTexts.Count > 0)
        {
            var maxSizes = new float[overlayTexts[0].Texts.Length];
            for(var i = 0; i < maxSizes.Length; i++)
            {
                maxSizes[i] = overlayTexts.Select(x => ImGui.CalcTextSize(x.Texts[i].Text).X).Max();
            }
            foreach(var x in overlayTexts)
            {
                var cur = ImGui.GetCursorPos();
                for(var i = x.Texts.Length - 1; i >= 0; i--)
                {
                    var width = maxSizes[i..].Sum() + (maxSizes[i..].Length - 1) * ImGui.CalcTextSize("      ").X;
                    ImGui.SetCursorPos(new(x.Curpos.X - width, x.Curpos.Y));
                    if(statusTextWidth < width) statusTextWidth = width;
                    ImGuiEx.Text(x.Texts[i].Warning ? ImGuiColors.DalamudOrange : null, x.Texts[i].Text);
                }
                ImGui.SetCursorPos(cur);
            }
        }
    }

    public static float CollapsingHeaderSpacingsWidth => ImGui.GetStyle().FramePadding.X * 2f + ImGui.GetStyle().ItemSpacing.X * 2 + ImGui.CalcTextSize("▲...").X;

    public static string GetCutCharaString(this OfflineCharacterData data, float statusTextWidth)
    {
        var chstr = Censor.Character(data.Name, data.World);
        var mod = false;
        while(ImGui.CalcTextSize(chstr).X > ImGui.GetContentRegionAvail().X - statusTextWidth - UIUtils.CollapsingHeaderSpacingsWidth && chstr.Length > 5)
        {
            mod = true;
            chstr = chstr[0..^1];
        }
        if(mod) chstr += "...";
        return chstr;
    }

    internal static void SliderIntFrameTimeAsFPS(string name, ref int frameTime, int min = 1)
    {
        var fps = 60;
        if(frameTime != 0)
        {
            fps = GetFPSFromMSPT(frameTime);
        }
        ImGuiEx.SliderInt(name, ref fps, min, 60, fps == 60 ? Loc.T("Unlimited") : null, ImGuiSliderFlags.AlwaysClamp);
        frameTime = fps == 60 ? 0 : (int)(1000f / fps);
    }

    public static int GetFPSFromMSPT(int frameTime)
    {
        return frameTime == 0 ? 60 : (int)(1000f / frameTime);
    }

    internal static void QRA(string text, ref LimitedKeys key)
    {
        if(DrawKeybind(text, ref key))
        {
            P.quickSellItems.Toggle();
        }
        ImGui.SameLine();
        ImGuiEx.Text(Loc.T("+ right click"));
    }

    private static string KeyInputActive = null;
    internal static bool DrawKeybind(string text, ref LimitedKeys key)
    {
        var ret = false;
        ImGui.PushID(text);
        ImGuiEx.Text($"{text}:");
        ImGui.Dummy(new(20, 1));
        ImGui.SameLine();
        ImGuiEx.SetNextItemWidthScaled(200f);
        if(ImGui.BeginCombo("##inputKey", $"{key}", ImGuiComboFlags.HeightLarge))
        {
            if(text == KeyInputActive)
            {
                ImGuiEx.Text(ImGuiColors.DalamudYellow, Loc.T("Now press new key..."));
                foreach(var x in Enum.GetValues<LimitedKeys>())
                {
                    if(IsKeyPressed(x))
                    {
                        KeyInputActive = null;
                        key = x;
                        ret = true;
                        break;
                    }
                }
            }
            else
            {
                if(ImGui.Selectable(Loc.T("Auto-detect new key"), false, ImGuiSelectableFlags.DontClosePopups))
                {
                    KeyInputActive = text;
                }
                ImGuiEx.Text(Loc.T("Select key manually:"));
                ImGuiEx.SetNextItemFullWidth();
                ImGuiEx.EnumCombo("##selkeyman", ref key);
            }
            ImGui.EndCombo();
        }
        else
        {
            if(text == KeyInputActive)
            {
                KeyInputActive = null;
            }
        }
        if(key != LimitedKeys.None)
        {
            ImGui.SameLine();
            if(ImGuiEx.IconButton(FontAwesomeIcon.Trash))
            {
                key = LimitedKeys.None;
                ret = true;
            }
        }
        ImGui.PopID();
        return ret;
    }
}
