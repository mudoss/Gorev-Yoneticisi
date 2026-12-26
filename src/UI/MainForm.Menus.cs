using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GörevYöneticisi
{
    public sealed partial class MainForm
    {
        // Labels and order follow Taskmgr's menu resource #30205.
        List<MenuItem> BuildFileMenu()
        {
            var l = new List<MenuItem>
            {
                new MenuItem(Localization.Translate("Run &new task"), () => RunDialog.ShowAsync(this)) { Id = 30467 },
            };
            if (!Sys.IsElevated) l.Add(new MenuItem(Localization.Translate("Run as a&dministrator"), () => Elevation.RestartElevated(this)));
            l.Add(new MenuItem(Localization.Translate("E&xit"), Close) { Id = 30435 });
            return l;
        }

        List<MenuItem> BuildOptionsMenu()
        {
            var tabs = new List<MenuItem>();
            string[] labels = { Localization.Translate("P&rocesses"), Localization.Translate("P&erformance"), Localization.Translate("App h&istory"), Localization.Translate("S&tartup"), Localization.Translate("&Users"), Localization.Translate("Detai&ls"), Localization.Translate("Ser&vices") };
            for (int i = 0; i < 7; i++)
            {
                int t = i;
                tabs.Add(MenuItem.RadioItem(labels[i], () => DefaultTab == t, () => { DefaultTab = t; Tabs.DefaultTab = t; Settings.SetInt("DefaultTab", t); Settings.Save(); }));
            }
            return new List<MenuItem>
            {
                MenuItem.Check(Localization.Translate("&Always on top"), () => AlwaysOnTop, ToggleAlwaysOnTop),
                MenuItem.Check(Localization.Translate("&Minimize on use"), () => MinimizeOnUse, () => { MinimizeOnUse = !MinimizeOnUse; SaveSettings(); }),
                MenuItem.Check(Localization.Translate("&Hide when minimized"), () => HideWhenMinimized, () => { HideWhenMinimized = !HideWhenMinimized; SaveSettings(); }),
                MenuItem.Popup(Localization.Translate("Set &default tab"), tabs),
                MenuItem.Sep(),
                MenuItem.Check(Localization.Translate("&Show full account name"), () => ShowFullAccountName, () => { ShowFullAccountName = !ShowFullAccountName; SaveSettings(); foreach (var p in Pages) p?.DataUpdated(); }),
                MenuItem.Sep(),
                MenuItem.Check(Localization.Translate("Show history for all &processes"), () => ShowHistoryAllProcesses, () => { ShowHistoryAllProcesses = !ShowHistoryAllProcesses; SaveSettings(); (Pages[2] as AppHistoryPage)?.Reload(); }),
                MenuItem.Sep(),
                MenuItem.Popup(Localization.Current == "tr" ? "Dil" : "Language", new List<MenuItem>
                {
                    MenuItem.RadioItem(Localization.Translate("Windows language (System)"), () => Settings.Get(Localization.SettingKey, "system") == "system", () => ChangeLanguage("system")),
                    MenuItem.RadioItem("English", () => Settings.Get(Localization.SettingKey, "system") == "en", () => ChangeLanguage("en")),
                    MenuItem.RadioItem("Türkçe", () => Settings.Get(Localization.SettingKey, "system") == "tr", () => ChangeLanguage("tr")),
                }),
            };
        }

        void ChangeLanguage(string language)
        {
            if (Settings.Get(Localization.SettingKey, "system") == language) return;
            Settings.Set(Localization.SettingKey, language);
            Settings.Save();
            // Recreate the complete UI so custom-drawn controls and cached labels use the new language.
            // --replace waits for this window to disappear before opening the new process,
            // avoiding the single-instance handoff racing the restart.
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Program.ExePath, "--replace") { UseShellExecute = false }); }
            catch (Exception ex) { ErrorLog.Write("Language restart", ex); }
            Close();
        }

        public void ToggleAlwaysOnTop()
        {
            AlwaysOnTop = !AlwaysOnTop;
            TopMost = AlwaysOnTop && !TestHook.Enabled;
            SaveSettings();
        }

        List<MenuItem> BuildViewMenu()
        {
            var speeds = new List<MenuItem>();
            string[] labels = { Localization.Translate("&High"), Localization.Translate("&Normal"), Localization.Translate("&Low"), Localization.Translate("&Paused") };
            for (int i = 0; i < 4; i++)
            {
                int s = i;
                speeds.Add(MenuItem.RadioItem(labels[i], () => UpdateSpeed == s, () => { SetUpdateSpeed(s); SaveSettings(); }));
            }
            var l = new List<MenuItem>
            {
                new MenuItem("&Refresh now\tF5", Data.RefreshNow) { Id = 30476 },
                MenuItem.Popup(Localization.Translate("&Update speed"), speeds),
            };
            var extra = CurrentPage?.ViewMenuItems();
            if (extra != null && extra.Count > 0) { l.Add(MenuItem.Sep()); l.AddRange(extra); }
            return l;
        }

        /// <summary>The View menu items shared by the tabs with expandable rows.</summary>
        public List<MenuItem> ExpandCollapseItems(Page p) => new List<MenuItem>
        {
            new MenuItem(Localization.Translate("&Expand all"), () => p.ExpandAll(true)) { Id = 30479 },
            new MenuItem(Localization.Translate("&Collapse all"), () => p.ExpandAll(false)) { Id = 30480 },
        };

        public List<MenuItem> StatusValuesMenu() => new List<MenuItem>
        {
            MenuItem.Popup(Localization.Translate("&Status values"), new List<MenuItem>
            {
                MenuItem.RadioItem(Localization.Translate("&Show suspended status"), () => ShowSuspendedStatus, () => { ShowSuspendedStatus = true; SaveSettings(); CurrentPage?.DataUpdated(); }),
                MenuItem.RadioItem(Localization.Translate("&Hide suspended status"), () => !ShowSuspendedStatus, () => { ShowSuspendedStatus = false; SaveSettings(); CurrentPage?.DataUpdated(); }),
            }),
        };

        /// <summary>Shows a context menu at a screen point.</summary>
        public void ShowContextMenu(List<MenuItem> items, System.Drawing.Point screen)
        {
            if (items == null || items.Count == 0) return;
            // drop leading/trailing/duplicate separators left by hidden items
            var clean = new List<MenuItem>();
            foreach (var it in items)
            {
                if (it == null) continue;
                if (it.Separator && (clean.Count == 0 || clean[clean.Count - 1].Separator)) continue;
                clean.Add(it);
            }
            while (clean.Count > 0 && clean[clean.Count - 1].Separator) clean.RemoveAt(clean.Count - 1);
            if (clean.Count == 0) return;
            var m = new MenuPopup(D.Value, clean);
            m.ShowAtPoint(screen);
        }
    }
}
