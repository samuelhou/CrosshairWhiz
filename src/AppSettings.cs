using System;
using System.Drawing;
using System.IO;

namespace CrosshairWhiz
{
    public class AppSettings
    {
        public string Language { get; set; }
        public bool IsCrosshairVisible { get; set; }
        public bool IsClickThrough { get; set; }
        public CrosshairType Type { get; set; }
        public string HexColor { get; set; }
        public int Size { get; set; }
        public int Thickness { get; set; }
        public int Gap { get; set; }
        public bool ShowOutline { get; set; }
        public string HexOutlineColor { get; set; }
        public int OpacityPercent { get; set; }
        public float RotationAngle { get; set; }

        // Custom Image Crosshair properties
        public bool UseCustomImage { get; set; }
        public string CustomImagePath { get; set; }
        public int CustomImageScale { get; set; }

        // Multi-Monitor Target Display Selector
        public int TargetMonitorIndex { get; set; }

        public string ToggleHotkey { get; set; }
        public string LockHotkey { get; set; }
        public string ColorCycleHotkey { get; set; }
        public string PatternCycleHotkey { get; set; }
        public int OffsetX { get; set; }
        public int OffsetY { get; set; }
        public string AuthorBranding { get; set; }

        private static string SettingsFilePath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string folder = Path.Combine(appData, "CrosshairWhiz");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                return Path.Combine(folder, "config.ini");
            }
        }

        public AppSettings()
        {
            Language = "en";
            IsCrosshairVisible = true;
            IsClickThrough = true;
            Type = CrosshairType.CrossDot;
            HexColor = "#00FFFF";
            Size = 14;
            Thickness = 2;
            Gap = 5;
            ShowOutline = true;
            HexOutlineColor = "#000000";
            OpacityPercent = 100;
            RotationAngle = 0;

            UseCustomImage = false;
            CustomImagePath = "";
            CustomImageScale = 100;

            TargetMonitorIndex = 0; // Default to Primary Gaming Display

            ToggleHotkey = "F6";
            LockHotkey = "F7";
            ColorCycleHotkey = "F8";
            PatternCycleHotkey = "F9";
            OffsetX = 0;
            OffsetY = 0;
            AuthorBranding = "by whiz kid";
        }

        public Color GetColor()
        {
            try { return ColorTranslator.FromHtml(HexColor); }
            catch { return Color.Cyan; }
        }

        public Color GetOutlineColor()
        {
            try { return ColorTranslator.FromHtml(HexOutlineColor); }
            catch { return Color.Black; }
        }

        public static AppSettings Load()
        {
            AppSettings settings = new AppSettings();
            bool languageInFile = false;
            try
            {
                string path = SettingsFilePath;
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    foreach (string line in lines)
                    {
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#") || !line.Contains("=")) continue;
                        string[] parts = line.Split(new char[] { '=' }, 2);
                        string key = parts[0].Trim();
                        string val = parts[1].Trim();

                        if (key.Equals("Language", StringComparison.OrdinalIgnoreCase)) { settings.Language = val; languageInFile = true; }
                        else if (key.Equals("IsCrosshairVisible", StringComparison.OrdinalIgnoreCase)) settings.IsCrosshairVisible = bool.Parse(val);
                        else if (key.Equals("IsClickThrough", StringComparison.OrdinalIgnoreCase)) settings.IsClickThrough = bool.Parse(val);
                        else if (key.Equals("Type", StringComparison.OrdinalIgnoreCase)) settings.Type = (CrosshairType)Enum.Parse(typeof(CrosshairType), val);
                        else if (key.Equals("HexColor", StringComparison.OrdinalIgnoreCase)) settings.HexColor = val;
                        else if (key.Equals("Size", StringComparison.OrdinalIgnoreCase)) settings.Size = int.Parse(val);
                        else if (key.Equals("Thickness", StringComparison.OrdinalIgnoreCase)) settings.Thickness = int.Parse(val);
                        else if (key.Equals("Gap", StringComparison.OrdinalIgnoreCase)) settings.Gap = int.Parse(val);
                        else if (key.Equals("ShowOutline", StringComparison.OrdinalIgnoreCase)) settings.ShowOutline = bool.Parse(val);
                        else if (key.Equals("HexOutlineColor", StringComparison.OrdinalIgnoreCase)) settings.HexOutlineColor = val;
                        else if (key.Equals("OpacityPercent", StringComparison.OrdinalIgnoreCase)) settings.OpacityPercent = int.Parse(val);
                        else if (key.Equals("RotationAngle", StringComparison.OrdinalIgnoreCase)) settings.RotationAngle = float.Parse(val);
                        else if (key.Equals("UseCustomImage", StringComparison.OrdinalIgnoreCase)) settings.UseCustomImage = bool.Parse(val);
                        else if (key.Equals("CustomImagePath", StringComparison.OrdinalIgnoreCase)) settings.CustomImagePath = val;
                        else if (key.Equals("CustomImageScale", StringComparison.OrdinalIgnoreCase)) settings.CustomImageScale = int.Parse(val);
                        else if (key.Equals("TargetMonitorIndex", StringComparison.OrdinalIgnoreCase)) settings.TargetMonitorIndex = int.Parse(val);
                        else if (key.Equals("ToggleHotkey", StringComparison.OrdinalIgnoreCase)) settings.ToggleHotkey = val;
                        else if (key.Equals("LockHotkey", StringComparison.OrdinalIgnoreCase)) settings.LockHotkey = val;
                        else if (key.Equals("ColorCycleHotkey", StringComparison.OrdinalIgnoreCase)) settings.ColorCycleHotkey = val;
                        else if (key.Equals("PatternCycleHotkey", StringComparison.OrdinalIgnoreCase)) settings.PatternCycleHotkey = val;
                        else if (key.Equals("OffsetX", StringComparison.OrdinalIgnoreCase)) settings.OffsetX = int.Parse(val);
                        else if (key.Equals("OffsetY", StringComparison.OrdinalIgnoreCase)) settings.OffsetY = int.Parse(val);
                    }
                }
            }
            catch { }

            // No Language value in config (first run or older config): follow the Windows UI language.
            // An explicit value in the config always wins.
            if (!languageInFile || string.IsNullOrEmpty(settings.Language) || settings.Language.Trim().Length == 0)
            {
                settings.Language = LanguageManager.DetectSystemLanguage();
            }
            settings.Language = LanguageManager.Normalize(settings.Language);

            return settings;
        }

        public void Save()
        {
            try
            {
                string path = SettingsFilePath;
                string content = string.Format(
                    "Language={0}\nIsCrosshairVisible={1}\nIsClickThrough={2}\nType={3}\nHexColor={4}\nSize={5}\nThickness={6}\nGap={7}\nShowOutline={8}\nHexOutlineColor={9}\nOpacityPercent={10}\nRotationAngle={11}\nUseCustomImage={12}\nCustomImagePath={13}\nCustomImageScale={14}\nTargetMonitorIndex={15}\nToggleHotkey={16}\nLockHotkey={17}\nColorCycleHotkey={18}\nPatternCycleHotkey={19}\nOffsetX={20}\nOffsetY={21}\nAuthorBranding={22}\n",
                    Language, IsCrosshairVisible, IsClickThrough, Type, HexColor, Size, Thickness, Gap, ShowOutline, HexOutlineColor, OpacityPercent, RotationAngle, UseCustomImage, CustomImagePath, CustomImageScale, TargetMonitorIndex, ToggleHotkey, LockHotkey, ColorCycleHotkey, PatternCycleHotkey, OffsetX, OffsetY, AuthorBranding
                );
                File.WriteAllText(path, content);
            }
            catch { }
        }
    }
}
