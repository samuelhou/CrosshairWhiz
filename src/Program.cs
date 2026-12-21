using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace CrosshairWhiz
{
    static class Program
    {
        private const int HOTKEY_ID_TOGGLE = 1;
        private const int HOTKEY_ID_LOCK = 2;
        private const int HOTKEY_ID_COLOR_CYCLE = 3;
        private const int HOTKEY_ID_PATTERN_CYCLE = 4;

        private static readonly uint WM_SHOW_STUDIO = Win32Api.RegisterWindowMessage("CROSSHAIRWHIZ_SHOW_STUDIO");

        private static Mutex mutex;
        private static NotifyIcon notifyIcon;
        private static CrosshairForm crosshairForm;
        private static HotkeyWindow hotkeyWindow;
        private static AppSettings settings;
        private static SettingsForm openSettingsForm = null;

        private static readonly string[] ColorCycleList = new string[]
        {
            "#00FFFF", // Cyan
            "#FF0055", // Neon Red
            "#00FF66", // Green
            "#FFFF00", // Yellow
            "#AA00FF", // Purple
            "#FFFFFF", // White
            "#FF1493", // Hot Pink
            "#007AFF", // Deep Blue
            "#FF8C00"  // Orange
        };
        private static int colorCycleIndex = 0;

        [STAThread]
        static void Main()
        {
            bool createdNew;
            mutex = new Mutex(true, "CrosshairWhiz_SingleInstance_Mutex", out createdNew);

            if (!createdNew)
            {
                Win32Api.PostMessage((IntPtr)Win32Api.HWND_BROADCAST, WM_SHOW_STUDIO, IntPtr.Zero, IntPtr.Zero);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Win32Api.SetProcessDPIAware();
            }
            catch { }

            settings = AppSettings.Load();
            LanguageManager.CurrentLanguage = settings.Language ?? "en";

            crosshairForm = new CrosshairForm(settings);
            crosshairForm.Show();

            // Create NotifyIcon
            Icon appIcon = SystemIcons.Application;
            try
            {
                appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            notifyIcon = new NotifyIcon
            {
                Icon = appIcon,
                Text = "CrosshairWhiz v2.0 Studio by whiz kid",
                Visible = true
            };

            BuildTrayMenu();
            notifyIcon.DoubleClick += delegate { OpenStudio(); };

            hotkeyWindow = new HotkeyWindow(WM_SHOW_STUDIO);
            hotkeyWindow.TogglePressed += delegate { ToggleVisibility(); };
            hotkeyWindow.LockPressed += delegate { ToggleClickThrough(); };
            hotkeyWindow.ColorCyclePressed += delegate { CycleColor(); };
            hotkeyWindow.PatternCyclePressed += delegate { CyclePattern(); };
            hotkeyWindow.StudioRequested += delegate { OpenStudio(); };

            RegisterHotkeys();

            LanguageManager.CurrentLanguage = settings.Language ?? "en";
            string balloonTitle = LanguageManager.GetString("BalloonTitle");
            string balloonBody = LanguageManager.Format("BalloonBody", settings.ToggleHotkey, settings.LockHotkey, settings.ColorCycleHotkey, settings.PatternCycleHotkey);

            notifyIcon.ShowBalloonTip(3000, balloonTitle, balloonBody, ToolTipIcon.Info);

            Application.Run();

            GC.KeepAlive(mutex);
        }

        public static void BuildTrayMenu()
        {
            ContextMenuStrip trayMenu = new ContextMenuStrip();

            ToolStripMenuItem headerItem = new ToolStripMenuItem(LanguageManager.GetString("TrayHeader"));
            headerItem.Enabled = false;
            headerItem.Font = new Font(trayMenu.Font, FontStyle.Bold);

            trayMenu.Items.Add(headerItem);
            trayMenu.Items.Add("-");
            trayMenu.Items.Add(string.Format("{0} ({1})", LanguageManager.GetString("TrayToggle"), settings.ToggleHotkey), null, delegate { ToggleVisibility(); });
            trayMenu.Items.Add(string.Format("{0} ({1})", LanguageManager.GetString("TrayLock"), settings.LockHotkey), null, delegate { ToggleClickThrough(); });
            trayMenu.Items.Add(LanguageManager.Format("TrayCycleColor", settings.ColorCycleHotkey), null, delegate { CycleColor(); });
            trayMenu.Items.Add(LanguageManager.Format("TrayCyclePattern", settings.PatternCycleHotkey), null, delegate { CyclePattern(); });
            trayMenu.Items.Add(LanguageManager.GetString("TrayStudio"), null, delegate { OpenStudio(); });
            trayMenu.Items.Add(LanguageManager.GetString("TrayUpdates"), null, delegate { ShowUpdateNotes(); });
            trayMenu.Items.Add("-");
            trayMenu.Items.Add(LanguageManager.GetString("TrayAbout"), null, delegate { ShowAbout(); });
            trayMenu.Items.Add(LanguageManager.GetString("TrayExit"), null, delegate { ExitApp(); });

            notifyIcon.ContextMenuStrip = trayMenu;
        }

        private static void ParseHotkey(string str, out uint mod, out uint vk)
        {
            mod = 0;
            vk = 0x75; // VK_F6 default

            if (string.IsNullOrEmpty(str)) return;
            string s = str.Trim();

            if (s.Contains("Ctrl")) mod |= Win32Api.MOD_CONTROL;
            if (s.Contains("Shift")) mod |= Win32Api.MOD_SHIFT;
            if (s.Contains("Alt")) mod |= Win32Api.MOD_ALT;

            string keyToken = s;
            if (s.Contains("+"))
            {
                string[] parts = s.Split('+');
                keyToken = parts[parts.Length - 1].Trim();
            }

            string upper = keyToken.ToUpper();
            if (upper.StartsWith("F") && upper.Length <= 3)
            {
                int fNum;
                if (int.TryParse(upper.Substring(1), out fNum) && fNum >= 1 && fNum <= 12)
                {
                    vk = (uint)(0x70 + (fNum - 1));
                }
            }
            else if (upper.Length == 1)
            {
                char c = upper[0];
                if (c >= 'A' && c <= 'Z') vk = (uint)c;
                else if (c >= '0' && c <= '9') vk = (uint)c;
            }
        }

        private static void RegisterHotkeys()
        {
            Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_TOGGLE);
            Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_LOCK);
            Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_COLOR_CYCLE);
            Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_PATTERN_CYCLE);

            uint mod1, vk1; ParseHotkey(settings.ToggleHotkey, out mod1, out vk1);
            Win32Api.RegisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_TOGGLE, mod1, vk1);

            uint mod2, vk2; ParseHotkey(settings.LockHotkey, out mod2, out vk2);
            Win32Api.RegisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_LOCK, mod2, vk2);

            uint mod3, vk3; ParseHotkey(settings.ColorCycleHotkey, out mod3, out vk3);
            Win32Api.RegisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_COLOR_CYCLE, mod3, vk3);

            uint mod4, vk4; ParseHotkey(settings.PatternCycleHotkey, out mod4, out vk4);
            Win32Api.RegisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_PATTERN_CYCLE, mod4, vk4);
        }

        private static void ToggleVisibility()
        {
            settings.IsCrosshairVisible = !settings.IsCrosshairVisible;
            settings.Save();
            crosshairForm.ApplySettings(settings);

            string title = "🎯 CrosshairWhiz";
            string msg = settings.IsCrosshairVisible ?
                LanguageManager.GetString("BalloonVisible") :
                LanguageManager.GetString("BalloonHidden");

            notifyIcon.ShowBalloonTip(1500, title, msg, ToolTipIcon.Info);
        }

        private static void ToggleClickThrough()
        {
            settings.IsClickThrough = !settings.IsClickThrough;
            settings.Save();
            crosshairForm.ApplySettings(settings);

            string title = LanguageManager.GetString("BalloonLockTitle");
            string msg = settings.IsClickThrough ?
                LanguageManager.GetString("BalloonLocked") :
                LanguageManager.GetString("BalloonUnlocked");

            notifyIcon.ShowBalloonTip(1500, title, msg, ToolTipIcon.Info);
        }

        private static void CycleColor()
        {
            colorCycleIndex = (colorCycleIndex + 1) % ColorCycleList.Length;
            settings.HexColor = ColorCycleList[colorCycleIndex];
            settings.Save();
            crosshairForm.ApplySettings(settings);

            string title = LanguageManager.GetString("BalloonColorTitle");
            string msg = LanguageManager.Format("BalloonColorSet", settings.HexColor);
            notifyIcon.ShowBalloonTip(1200, title, msg, ToolTipIcon.Info);
        }

        private static void CyclePattern()
        {
            Array values = Enum.GetValues(typeof(CrosshairType));
            int currentIndex = Array.IndexOf(values, settings.Type);
            int nextIndex = (currentIndex + 1) % values.Length;
            settings.Type = (CrosshairType)values.GetValue(nextIndex);
            settings.Save();
            crosshairForm.ApplySettings(settings);

            string title = LanguageManager.GetString("BalloonPatternTitle");
            string msg = LanguageManager.Format("BalloonPatternSet", LanguageManager.GetCrosshairName(settings.Type));
            notifyIcon.ShowBalloonTip(1200, title, msg, ToolTipIcon.Info);
        }

        private static void OpenStudio()
        {
            if (openSettingsForm != null && !openSettingsForm.IsDisposed)
            {
                openSettingsForm.Activate();
                return;
            }

            openSettingsForm = new SettingsForm(settings, delegate(AppSettings liveSettings) {
                settings = liveSettings;
                LanguageManager.CurrentLanguage = settings.Language ?? "en";
                RegisterHotkeys();
                crosshairForm.ApplySettings(settings);
                BuildTrayMenu();
            });

            openSettingsForm.Show();
        }

        private static void ShowUpdateNotes()
        {
            string updateTitle = LanguageManager.GetString("UpdateTitle");
            string updateBody = LanguageManager.GetString("UpdateText");

            MessageBox.Show(updateBody, updateTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ShowAbout()
        {
            string aboutText = LanguageManager.GetString("AboutText");

            MessageBox.Show(aboutText, LanguageManager.GetString("AboutTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ExitApp()
        {
            if (hotkeyWindow != null)
            {
                Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_TOGGLE);
                Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_LOCK);
                Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_COLOR_CYCLE);
                Win32Api.UnregisterHotKey(hotkeyWindow.Handle, HOTKEY_ID_PATTERN_CYCLE);
                hotkeyWindow.Dispose();
            }
            if (notifyIcon != null)
            {
                notifyIcon.Visible = false;
                notifyIcon.Dispose();
            }
            Application.Exit();
        }

        private class HotkeyWindow : NativeWindow, IDisposable
        {
            private readonly uint studioMsgId;
            public event Action TogglePressed;
            public event Action LockPressed;
            public event Action ColorCyclePressed;
            public event Action PatternCyclePressed;
            public event Action StudioRequested;

            public HotkeyWindow(uint studioMsgId)
            {
                this.studioMsgId = studioMsgId;
                CreateHandle(new CreateParams());
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == Win32Api.WM_HOTKEY)
                {
                    int id = m.WParam.ToInt32();
                    if (id == HOTKEY_ID_TOGGLE)
                    {
                        Action handler = TogglePressed;
                        if (handler != null) handler();
                    }
                    else if (id == HOTKEY_ID_LOCK)
                    {
                        Action handler = LockPressed;
                        if (handler != null) handler();
                    }
                    else if (id == HOTKEY_ID_COLOR_CYCLE)
                    {
                        Action handler = ColorCyclePressed;
                        if (handler != null) handler();
                    }
                    else if (id == HOTKEY_ID_PATTERN_CYCLE)
                    {
                        Action handler = PatternCyclePressed;
                        if (handler != null) handler();
                    }
                }
                else if (studioMsgId != 0 && m.Msg == studioMsgId)
                {
                    Action handler = StudioRequested;
                    if (handler != null) handler();
                }
                base.WndProc(ref m);
            }

            public void Dispose()
            {
                DestroyHandle();
            }
        }
    }
}
