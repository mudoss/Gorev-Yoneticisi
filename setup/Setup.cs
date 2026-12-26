using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace GörevYöneticisiKurulum
{
    static class Program
    {
        public static bool Tr;
        public static string L(string tr, string en) { return Tr ? tr : en; }
        public const string Marker = "GörevYöneticisi";
        public const string TaskName = "GörevYöneticisi";
        public const string IfeoPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\taskmgr.exe";

        [STAThread]
        static void Main(string[] args)
        {
            Tr = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr";
            C.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool uninstall = args.Length > 0 && (args[0] == "--uninstall" || args[0] == "/uninstall");
            if (uninstall)
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
                if (MessageBox.Show(L("Görev Yöneticisi kaldırılsın mı?", "Remove Görev Yöneticisi?"), L("Kaldır", "Remove"), MessageBoxButtons.YesNo) == DialogResult.Yes)
                    Uninstall(dir);
                return;
            }
            Application.Run(new SetupForm());
        }

        public static void ApplyHook(string dir)
        {
            string launcher = Path.Combine(dir, "GörevYöneticisiLauncher.exe");
            string cmd = "\"" + launcher + "\"";
            foreach (RegistryView view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    using (RegistryKey k = baseKey.CreateSubKey(IfeoPath))
                    {
                        string prev = k.GetValue("Debugger") as string;
                        string ours = k.GetValue(Marker) as string;
                        if (!string.IsNullOrEmpty(prev) && !IsOurDebugger(prev) && string.IsNullOrEmpty(ours))
                            k.SetValue(Marker + ".PreviousDebugger", prev);
                        k.SetValue("Debugger", cmd);
                        if (string.IsNullOrEmpty(ours)) k.SetValue(Marker, "value");
                    }
                }
                catch { }
            }
        }

        public static void RevertHook()
        {
            foreach (RegistryView view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    using (RegistryKey k = baseKey.OpenSubKey(IfeoPath, true))
                    {
                        if (k == null) continue;
                        string dbg = k.GetValue("Debugger") as string;
                        string prev = k.GetValue(Marker + ".PreviousDebugger") as string;
                        string mark = k.GetValue(Marker) as string;
                        if (IsOurDebugger(dbg))
                        {
                            if (!string.IsNullOrEmpty(prev)) k.SetValue("Debugger", prev);
                            else k.DeleteValue("Debugger", false);
                        }
                        k.DeleteValue(Marker + ".PreviousDebugger", false);
                        k.DeleteValue(Marker, false);
                        try
                        {
                            if (k.ValueCount == 0 && k.SubKeyCount == 0)
                                baseKey.DeleteSubKey(IfeoPath, false);
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }

        static bool IsOurDebugger(string v)
        {
            return !string.IsNullOrEmpty(v) && v.IndexOf("GörevYöneticisiLauncher.exe", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void CreateTask(string dir)
        {
            try
            {
                string exe = Path.Combine(dir, "GörevYöneticisi.exe");
                string sid = WindowsIdentity.GetCurrent().User.Value;
                string xml = BuildTaskXml(exe, dir, sid);
                string tmp = Path.Combine(Path.GetTempPath(), "GörevYöneticisi-task.xml");
                File.WriteAllText(tmp, xml, Encoding.Unicode);
                var psi = new ProcessStartInfo("schtasks.exe", "/Create /TN \"" + TaskName + "\" /XML \"" + tmp + "\" /F")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (var p = Process.Start(psi)) { p.WaitForExit(10000); }
                try { File.Delete(tmp); } catch { }
            }
            catch { }
        }

        public static void RemoveTask()
        {
            try
            {
                var psi = new ProcessStartInfo("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (var p = Process.Start(psi)) { p.WaitForExit(10000); }
            }
            catch { }
        }

        static string BuildTaskXml(string exe, string dir, string sid)
        {
            string desc = "Starts Görev Yöneticisi - Koyu Mod elevated without a UAC prompt. Created by setup.";
            return "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\n" +
                "<Task version=\"1.4\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\n" +
                "  <RegistrationInfo>\n" +
                "    <Description>" + EscapeXml(desc) + "</Description>\n" +
                "    <URI>\\" + TaskName + "</URI>\n" +
                "  </RegistrationInfo>\n" +
                "  <Triggers />\n" +
                "  <Principals>\n" +
                "    <Principal id=\"Author\">\n" +
                "      <UserId>" + sid + "</UserId>\n" +
                "      <LogonType>InteractiveToken</LogonType>\n" +
                "      <RunLevel>HighestAvailable</RunLevel>\n" +
                "    </Principal>\n" +
                "  </Principals>\n" +
                "  <Settings>\n" +
                "    <MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy>\n" +
                "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\n" +
                "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\n" +
                "    <AllowHardTerminate>false</AllowHardTerminate>\n" +
                "    <StartWhenAvailable>false</StartWhenAvailable>\n" +
                "    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>\n" +
                "    <IdleSettings>\n" +
                "      <StopOnIdleEnd>false</StopOnIdleEnd>\n" +
                "      <RestartOnIdle>false</RestartOnIdle>\n" +
                "    </IdleSettings>\n" +
                "    <AllowStartOnDemand>true</AllowStartOnDemand>\n" +
                "    <Enabled>true</Enabled>\n" +
                "    <Hidden>false</Hidden>\n" +
                "    <RunOnlyIfIdle>false</RunOnlyIfIdle>\n" +
                "    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\n" +
                "    <Priority>4</Priority>\n" +
                "  </Settings>\n" +
                "  <Actions Context=\"Author\">\n" +
                "    <Exec>\n" +
                "      <Command>\"" + EscapeXml(exe) + "\"</Command>\n" +
                "      <Arguments>--from-task $(Arg0)</Arguments>\n" +
                "      <WorkingDirectory>" + EscapeXml(dir) + "</WorkingDirectory>\n" +
                "    </Exec>\n" +
                "  </Actions>\n" +
                "</Task>\n";
        }

        static string EscapeXml(string s)
        {
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        static void Uninstall(string dir)
        {
            RemoveTask();
            RevertHook();
            string desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Görev Yöneticisi.lnk");
            string startMenu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), @"Programs\Görev Yöneticisi.lnk");
            try { if (File.Exists(desktop)) File.Delete(desktop); } catch { }
            try { if (File.Exists(startMenu)) File.Delete(startMenu); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\GörevYöneticisi", false); } catch { }
            string self = Assembly.GetExecutingAssembly().Location;
            foreach (string f in Directory.GetFiles(dir))
            {
                if (string.Equals(f, self, StringComparison.OrdinalIgnoreCase)) continue;
                try { File.Delete(f); } catch { }
            }
            try { File.Delete(Path.Combine(dir, "installed-by-build.ps1.txt")); } catch { }
            try
            {
                string cmd = "ping 127.0.0.1 -n 3 >nul & del /f /q \"" + self + "\" & rmdir /s /q \"" + dir + "\"";
                Process.Start(new ProcessStartInfo("cmd.exe", "/c " + cmd) { UseShellExecute = false, CreateNoWindow = true });
            }
            catch { }
        }
    }

    static class C
    {
        public static Color Bg, Panel, Panel2, Border, Text, Dim, Accent, AccentDark, AccentLight, TextOnAccent;
        public static bool Dark, Win11Style;
        public static float Scale = 1f;
        public static int S(int v) { return (int)Math.Round(v * Scale); }
        static Color Cc(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }
        static Color Blend(Color a, Color b, double t)
        {
            return Color.FromArgb(255, (int)(a.R * t + b.R * (1 - t)), (int)(a.G * t + b.G * (1 - t)), (int)(a.B * t + b.B * (1 - t)));
        }
        public static void Init()
        {
            try { using (var g = Graphics.FromHwnd(IntPtr.Zero)) Scale = g.DpiX / 96f; } catch { }
            Dark = false;
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    if (k != null) Dark = Convert.ToInt32(k.GetValue("AppsUseLightTheme", 1)) == 0;
            }
            catch { }
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    int b;
                    if (k != null && int.TryParse(k.GetValue("CurrentBuildNumber") as string, out b)) Win11Style = b >= 22000;
                }
            }
            catch { }
            Color acc = Cc(0x0078D4);
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent"))
                {
                    var pal = k != null ? k.GetValue("AccentPalette") as byte[] : null;
                    if (pal != null && pal.Length >= 20)
                        acc = Color.FromArgb(255, pal[12], pal[13], pal[14]);
                }
            }
            catch { }
            Accent = acc;
            AccentDark = Blend(acc, Color.Black, 0.78);
            AccentLight = Blend(acc, Color.White, Dark ? 0.55 : 0.75);
            double lum = 0.299 * acc.R + 0.587 * acc.G + 0.114 * acc.B;
            TextOnAccent = lum > 150 ? Color.Black : Color.White;
            if (Dark) { Bg = Cc(0x202020); Panel = Cc(0x2B2B2B); Panel2 = Cc(0x323232); Border = Cc(0x4E4E4E); Text = Cc(0xF2F2F2); Dim = Cc(0xAAAAAA); }
            else { Bg = Cc(0xF9F9F9); Panel = Cc(0xF3F3F3); Panel2 = Cc(0xFFFFFF); Border = Cc(0xD1D1D1); Text = Cc(0x1B1B1B); Dim = Cc(0x5F5F5F); }
        }
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        public static void StyleTitleBar(Form f)
        {
            if (f == null || !f.IsHandleCreated) return;
            try
            {
                int v = Dark ? 1 : 0;
                DwmSetWindowAttribute(f.Handle, 20, ref v, 4);
                int c = Win11Style ? 2 : 1;
                DwmSetWindowAttribute(f.Handle, 33, ref c, 4);
            }
            catch { }
        }
    }

    class SetupForm : Form
    {
        readonly TextBox folderBox;
        readonly Button btnBrowse, btnInstall, btnCancel, btnOpen;
        readonly Label statusLbl, doneLbl;
        string targetExe;

        public SetupForm()
        {
            const int W = 640;
            const int margin = 28;
            const int contentW = W - margin * 2;
            const int boxH = 32;
            const int btnH = 32;

            Text = Program.L("Görev Yöneticisi - Kurulum", "Görev Yöneticisi - Setup");
            BackColor = C.Bg; ForeColor = C.Text;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(C.S(W), C.S(380));
            MaximizeBox = false; MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);
            HandleCreated += (s, e) => C.StyleTitleBar(this);

            var head = new Panel { Left = 0, Top = 0, Width = C.S(W), Height = C.S(72), BackColor = C.Panel };
            var titleLbl = new Label { Text = "Görev Yöneticisi", Left = C.S(margin), Top = C.S(14), Width = C.S(contentW), Height = C.S(30), Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = C.Text, BackColor = Color.Transparent };
            var subLbl = new Label { Text = Program.L("Kurulum", "Setup"), Left = C.S(margin), Top = C.S(46), Width = C.S(contentW), Height = C.S(20), ForeColor = C.Dim, BackColor = Color.Transparent };
            head.Controls.Add(titleLbl); head.Controls.Add(subLbl);
            Controls.Add(head);

            var lblFolder = new Label { Text = Program.L("Kurulum klasörü:", "Installation folder:"), Left = C.S(margin), Top = C.S(88), Width = C.S(contentW), Height = C.S(20), ForeColor = C.Text };
            Controls.Add(lblFolder);

            int browseW = C.S(110);
            int boxW = C.S(contentW) - browseW - C.S(8);
            folderBox = new TextBox { Left = C.S(margin), Top = C.S(112), Width = boxW, Height = C.S(boxH), BackColor = C.Panel2, ForeColor = C.Text, BorderStyle = BorderStyle.FixedSingle, Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "GörevYöneticisi") };
            Controls.Add(folderBox);
            btnBrowse = new Button { Text = Program.L("Göz at", "Browse"), Left = C.S(margin) + boxW + C.S(8), Top = C.S(112), Width = browseW, Height = C.S(btnH), FlatStyle = FlatStyle.Flat, BackColor = C.Panel, ForeColor = C.Text, Font = new Font("Segoe UI", 9.5f) };
            btnBrowse.FlatAppearance.BorderSize = 1;
            btnBrowse.FlatAppearance.BorderColor = C.Border;
            btnBrowse.Click += (s, e) => { using (var d = new FolderBrowserDialog()) { d.SelectedPath = folderBox.Text; if (d.ShowDialog() == DialogResult.OK) folderBox.Text = d.SelectedPath; } };
            Controls.Add(btnBrowse);

            statusLbl = new Label { Text = Program.L("Hazır.", "Ready."), Left = C.S(margin), Top = C.S(160), Width = C.S(contentW), Height = C.S(36), ForeColor = C.Dim };
            Controls.Add(statusLbl);
            doneLbl = new Label { Text = "", Left = C.S(margin), Top = C.S(200), Width = C.S(contentW), Height = C.S(24), ForeColor = C.AccentLight, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            Controls.Add(doneLbl);

            int bw = C.S(110), bh = C.S(btnH);
            int btnTop = C.S(320);
            btnCancel = new Button { Text = Program.L("Vazgeç", "Cancel"), Left = C.S(margin) + C.S(contentW) - bw - C.S(8) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Panel, ForeColor = C.Text, Font = new Font("Segoe UI", 9.5f) };
            btnCancel.FlatAppearance.BorderSize = 1; btnCancel.FlatAppearance.BorderColor = C.Border;
            btnCancel.Click += (s, e) => Close();
            btnInstall = new Button { Text = Program.L("Kur", "Install"), Left = C.S(margin) + C.S(contentW) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Accent, ForeColor = C.TextOnAccent, Font = new Font("Segoe UI", 9.5f) };
            btnInstall.FlatAppearance.BorderSize = 1; btnInstall.FlatAppearance.BorderColor = C.AccentDark;
            btnInstall.Click += (s, e) => DoInstall();
            btnOpen = new Button { Text = Program.L("Aç", "Open"), Left = C.S(margin) + C.S(contentW) - bw, Top = btnTop, Width = bw, Height = bh, FlatStyle = FlatStyle.Flat, BackColor = C.Accent, ForeColor = C.TextOnAccent, Font = new Font("Segoe UI", 9.5f), Visible = false };
            btnOpen.FlatAppearance.BorderSize = 1; btnOpen.FlatAppearance.BorderColor = C.AccentDark;
            btnOpen.Click += (s, e) => { try { Process.Start(targetExe); } catch { } Close(); };
            Controls.Add(btnCancel); Controls.Add(btnInstall); Controls.Add(btnOpen);
        }

        void DoInstall()
        {
            string dir = folderBox.Text.Trim();
            if (string.IsNullOrEmpty(dir)) { statusLbl.Text = Program.L("Bir klasör seçin.", "Select a folder."); return; }
            btnInstall.Enabled = false; btnBrowse.Enabled = false;
            try
            {
                Directory.CreateDirectory(dir);
                var asm = Assembly.GetExecutingAssembly();
                targetExe = Path.Combine(dir, "GörevYöneticisi.exe");
                ExtractResource(asm, "GörevYöneticisi.exe", targetExe);
                string launcherExe = Path.Combine(dir, "GörevYöneticisiLauncher.exe");
                ExtractResource(asm, "GörevYöneticisiLauncher.exe", launcherExe);

                string desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Görev Yöneticisi.lnk");
                MakeShortcut(desktop, targetExe, dir);
                string sm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs");
                Directory.CreateDirectory(sm);
                MakeShortcut(Path.Combine(sm, "Görev Yöneticisi.lnk"), targetExe, dir);

                try
                {
                    using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\GörevYöneticisi"))
                    {
                        k.SetValue("DisplayName", "Görev Yöneticisi");
                        k.SetValue("DisplayVersion", "1.38");
                        k.SetValue("InstallLocation", dir);
                        k.SetValue("DisplayIcon", targetExe + ",0");
                        k.SetValue("UninstallString", "\"" + Assembly.GetExecutingAssembly().Location + "\" --uninstall");
                    }
                }
                catch { }

                Program.CreateTask(dir);
                Program.ApplyHook(dir);
                try { File.WriteAllText(Path.Combine(dir, "installed-by-build.ps1.txt"), "setup"); } catch { }

                statusLbl.Text = Program.L("Kurulum tamamlandı.", "Installation completed.");
                doneLbl.Text = dir;
                btnOpen.Visible = true; btnInstall.Visible = false;
                btnCancel.Text = Program.L("Kapat", "Close");
            }
            catch (Exception ex)
            {
                statusLbl.Text = Program.L("Hata: ", "Error: ") + ex.Message;
                btnInstall.Enabled = true;
            }
        }

        static void ExtractResource(Assembly asm, string suffix, string dest)
        {
            string found = null;
            foreach (string rn in asm.GetManifestResourceNames())
                if (rn.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) { found = rn; break; }
            if (found == null) throw new FileNotFoundException("Kaynak bulunamadı: " + suffix);
            using (Stream st = asm.GetManifestResourceStream(found))
            {
                if (st == null) throw new FileNotFoundException("Kaynak akışı açılamadı: " + found);
                using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write))
                    st.CopyTo(fs);
            }
        }

        static void MakeShortcut(string lnk, string target, string workdir)
        {
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(shellType);
                object sc = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type scType = sc.GetType();
                scType.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { target });
                scType.InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { workdir });
                scType.InvokeMember("IconLocation", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
                scType.InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "Görev Yöneticisi" });
                scType.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }
    }
}
