using System;
using System.Collections.Generic;
using System.Globalization;

namespace CrosshairWhiz
{
    /// <summary>
    /// Localization for CrosshairWhiz. Supported languages: English ("en"),
    /// Greek ("el") and Simplified Chinese ("zh"). Every user-facing string lives
    /// here so the Studio, tray menu, balloons and dialogs switch language together.
    /// </summary>
    public static class LanguageManager
    {
        public const string English = "en";
        public const string Greek = "el";
        public const string Chinese = "zh";

        private static string _currentLanguage = English;

        public static string CurrentLanguage
        {
            get { return _currentLanguage; }
            set { _currentLanguage = Normalize(value); }
        }

        public static string Normalize(string language)
        {
            if (string.IsNullOrEmpty(language)) return English;
            string l = language.Trim().ToLowerInvariant();
            if (l.StartsWith("zh", StringComparison.Ordinal)) return Chinese;
            if (l.StartsWith("el", StringComparison.Ordinal)) return Greek;
            return English;
        }

        public static string DetectSystemLanguage()
        {
            string name = CultureInfo.CurrentUICulture.Name;
            if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase)) return Chinese;
            if (name.StartsWith("el", StringComparison.OrdinalIgnoreCase)) return Greek;
            return English;
        }

        public static int LanguageToIndex(string language)
        {
            string l = Normalize(language);
            if (l == Chinese) return 2;
            if (l == Greek) return 1;
            return 0;
        }

        public static string LanguageFromIndex(int index)
        {
            if (index == 2) return Chinese;
            if (index == 1) return Greek;
            return English;
        }

        public static string GetLanguageName(int index)
        {
            if (index == 2) return "简体中文 (Simplified Chinese)";
            if (index == 1) return "Greek - Ελληνικά";
            return "English (Default)";
        }

        private static readonly Dictionary<string, string[]> Strings = BuildStrings();

        private static Dictionary<string, string[]> BuildStrings()
        {
            Dictionary<string, string[]> d = new Dictionary<string, string[]>(StringComparer.Ordinal);

            // ---- Studio window & tabs ----
            d["StudioTitle"] = new[] { "🎯 CrosshairWhiz Studio - by whiz kid", "", "🎯 CrosshairWhiz Studio — 作者 whiz kid" };
            d["TabThemes"] = new[] { "🎭 Preset Themes (10)", "🎭 Έτοιμα Themes (10)", "🎭 预设主题 (10)" };
            d["TabGallery"] = new[] { "🎨 Pattern Gallery (31)", "🎨 Συλλογή Σχεδίων (31)", "🎨 准星图案库 (31)" };
            d["TabCustomImage"] = new[] { "🖼️ Custom PNG Image", "🖼️ Δική μας Εικόνα PNG", "🖼️ 自定义图片" };
            d["TabStyle"] = new[] { "Crosshair Style", "Στόχαστρο & Στυλ", "准星样式" };
            d["TabPosition"] = new[] { "🎯 Displays & Position", "🎯 Οθόνες & Τοποθέτηση", "🎯 显示器与位置" };
            d["TabHotkeys"] = new[] { "Hotkeys & Controls", "Πλήκτρα Συντόμευσης", "热键与控制" };
            d["TabGeneral"] = new[] { "General & Language", "Γενικά & Γλώσσα", "通用与语言" };

            // ---- Style tab ----
            d["ColorLabel"] = new[] { "Crosshair Neon Color Preset:", "Χρώμα Στόχαστρου (Neon Preset):", "准星霓虹颜色预设：" };
            d["BtnCustomColor"] = new[] { "🎨 Custom Color", "", "🎨 自定义颜色" };
            d["SizeLabel"] = new[] { "Crosshair Size (Radius):", "Μέγεθος (Size):", "准星大小（半径）：" };
            d["ThicknessLabel"] = new[] { "Line Thickness (px):", "Πάχος Γραμμής (Thickness):", "线条粗细（像素）：" };
            d["GapLabel"] = new[] { "Center Gap (px):", "Κενό Κέντρου (Gap):", "中心间隙（像素）：" };
            d["OpacityLabel"] = new[] { "Opacity Level (%):", "Διαφάνεια (Opacity):", "不透明度 (%)：" };
            d["RotationLabel"] = new[] { "Rotation Angle (°):", "Περιστροφή (Rotation):", "旋转角度 (°)：" };
            d["OutlineCheck"] = new[] { "Show black contrast outline shadow", "Εμφάνιση μαύρου περιγράμματος (Outline Shadow)", "显示黑色描边以增强对比度" };
            d["PreviewHeader"] = new[] { "⚡ Live Canvas Preview", "", "⚡ 实时预览" };

            // ---- Custom image tab ----
            d["UseCustomImageCheck"] = new[] { "Enable Custom Imported Image Crosshair (PNG / JPG / BMP)", "Ενεργοποίηση Δικής μας Εικόνας Στόχαστρου (Custom PNG / JPG Image)", "启用自定义图片准星（PNG / JPG / BMP）" };
            d["BrowseImage"] = new[] { "📁 Browse Image...", "📁 Αναζήτηση Εικόνας...", "📁 浏览图片..." };
            d["ImageScaleLabel"] = new[] { "Custom Image Scale (%):", "Μέγεθος Εικόνας (Scale):", "图片缩放比例 (%)：" };
            d["NoImageSelected"] = new[] { "No Image Selected", "Δεν επιλέχθηκε εικόνα\n(No Image Loaded)", "未选择图片" };
            d["DlgSelectImageTitle"] = new[] { "Select Custom Crosshair Image", "", "选择自定义准星图片" };
            d["DlgImageFilter"] = new[] { "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.ico)|*.png;*.jpg;*.jpeg;*.bmp;*.ico|All Files (*.*)|*.*", "", "图片文件 (*.png;*.jpg;*.jpeg;*.bmp;*.ico)|*.png;*.jpg;*.jpeg;*.bmp;*.ico|所有文件 (*.*)|*.*" };

            // ---- Position tab ----
            d["MonitorLabel"] = new[] { "🖥️ Display / Monitor Selection:", "🖥️ Επιλογή Οθόνης (Display):", "🖥️ 显示器选择：" };
            d["MonitorItem"] = new[] { "Screen {0}: {1}x{2}{3}", "", "屏幕 {0}：{1}×{2}{3}" };
            d["MonitorPrimary"] = new[] { " (Primary Gaming Display)", "", "（主显示器）" };
            d["OffsetXLabel"] = new[] { "Horizontal Center Offset X (px):", "Οριζόντια Μετατόπιση X (Offset X):", "水平居中偏移 X（像素）：" };
            d["OffsetYLabel"] = new[] { "Vertical Center Offset Y (px):", "Κακόρυφη Μετατόπιση Y (Offset Y):", "垂直居中偏移 Y（像素）：" };

            // ---- Hotkeys tab ----
            d["ToggleHotkeyLabel"] = new[] { "Toggle Crosshair Visibility On/Off:", "Ενεργοποίηση / Απενεργοποίηση (Toggle On/Off):", "显示 / 隐藏准星：" };
            d["LockHotkeyLabel"] = new[] { "Toggle Click-Through Lock Mode:", "Κλείδωμα Click-Through (Game vs Edit):", "切换点击穿透锁定模式：" };
            d["ColorCycleLabel"] = new[] { "Cycle Neon Color In-Game:", "Αλλαγή Χρώματος στο Παιχνίδι:", "游戏中切换霓虹颜色：" };
            d["PatternCycleLabel"] = new[] { "Cycle Pattern In-Game:", "Εναλλαγή Σχεδίων στο Παιχνίδι:", "游戏中切换准星图案：" };
            d["ClickThroughCheck"] = new[] { "Enable Click-Through Mode (Mouse clicks pass to game)", "Ενεργοποίηση Click-Through (Το ποντίκι περνάει μέσα στο παιχνίδι)", "启用点击穿透（鼠标点击直接传给游戏）" };

            // ---- General tab ----
            d["LanguageLabel"] = new[] { "Language / Γλώσσα:", "Γλώσσα / Language:", "界面语言 / Language：" };

            // ---- Bottom buttons ----
            d["BtnApply"] = new[] { "🎯 Apply & Lock", "🎯 Εφαρμογή", "🎯 应用并锁定" };
            d["BtnReset"] = new[] { "🔄 Reset Defaults", "🔄 Επαναφορά", "🔄 恢复默认" };
            d["BtnClose"] = new[] { "Close Studio", "Έξοδος", "关闭设置" };

            // ---- Tray menu ----
            d["TrayHeader"] = new[] { "🎯 CrosshairWhiz — by whiz kid", "", "🎯 CrosshairWhiz — 作者 whiz kid" };
            d["TrayToggle"] = new[] { "🎯 Toggle Crosshair Visibility", "🎯 Εμφάνιση / Απόκρυψη Στόχαστρου", "🎯 显示 / 隐藏准星" };
            d["TrayLock"] = new[] { "🔒 Toggle Click-Through Lock", "🔒 Κλείδωμα / Ξεκλείδωμα Click-Through", "🔒 锁定 / 解锁点击穿透" };
            d["TrayCycleColor"] = new[] { "🎨 Cycle Color ({0})", "", "🎨 切换颜色 ({0})" };
            d["TrayCyclePattern"] = new[] { "🎯 Cycle Pattern ({0})", "", "🎯 切换准星图案 ({0})" };
            d["TrayStudio"] = new[] { "⚙️ Open Crosshair Studio", "⚙️ Crosshair Studio Ρυθμίσεις", "⚙️ 打开准星设置" };
            d["TrayUpdates"] = new[] { "📜 Version & Update Notes (v1.0)", "📜 Έκδοση & Νέα χαρακτηριστικά (v1.0)", "📜 版本与更新说明" };
            d["TrayAbout"] = new[] { "ℹ️ About CrosshairWhiz", "ℹ️ Σχετικά με το CrosshairWhiz", "ℹ️ 关于 CrosshairWhiz" };
            d["TrayExit"] = new[] { "❌ Exit", "❌ Έξοδος", "❌ 退出" };

            // ---- Balloon notifications ----
            d["BalloonTitle"] = new[] { "CrosshairWhiz v2.0 Active!", "CrosshairWhiz v2.0 Ενεργό!", "CrosshairWhiz v2.0 已启动！" };
            d["BalloonBody"] = new[] {
                "Hotkeys: {0} = Toggle, {1} = Lock, {2} = Color, {3} = Pattern",
                "Πλήκτρα: {0} = Εμφάνιση, {1} = Κλείδωμα, {2} = Χρώμα, {3} = Σχέδιο",
                "热键：{0} = 显示/隐藏，{1} = 锁定，{2} = 切换颜色，{3} = 切换图案"
            };
            d["BalloonVisible"] = new[] { "✔ Crosshair Visible", "✔ Στόχαστρο ΕΝΕΡΓΟ", "✔ 准星已显示" };
            d["BalloonHidden"] = new[] { "✖ Crosshair Hidden", "✖ Στόχαστρο ΑΠΕΝΕΡΓΟ", "✖ 准星已隐藏" };
            d["BalloonLockTitle"] = new[] { "🔒 Click-Through Lock", "", "🔒 点击穿透锁定" };
            d["BalloonLocked"] = new[] { "✔ Locked (Game Click-Through Active)", "✔ Κλειδωμένο (Game Mode)", "✔ 已锁定（游戏点击穿透模式）" };
            d["BalloonUnlocked"] = new[] { "🔓 Unlocked (Edit Mode)", "🔓 Ξεκλείδωτο (Edit Mode)", "🔓 已解锁（编辑模式）" };
            d["BalloonColorTitle"] = new[] { "🎨 Neon Color", "", "🎨 霓虹颜色" };
            d["BalloonColorSet"] = new[] { "Color set to: {0}", "", "颜色已设为：{0}" };
            d["BalloonPatternTitle"] = new[] { "🎯 Pattern Changed", "🎯 Νέο Σχέδιο Στόχαστρου", "🎯 准星图案已切换" };
            d["BalloonPatternSet"] = new[] { "Pattern: {0}", "", "图案：{0}" };

            // ---- About dialog ----
            d["AboutTitle"] = new[] { "About CrosshairWhiz by whiz kid", "", "关于 CrosshairWhiz" };
            d["AboutText"] = new[] {
                "🎯 CrosshairWhiz v2.0 Studio\n" +
                "Designed & Developed by whiz kid\n\n" +
                "A professional, native Windows Gaming Crosshair Overlay for PC games (RedM, CS2, Valorant, FiveM, COD, Apex, Fortnite).\n\n" +
                "- F6: Toggle Visibility\n" +
                "- F7: Toggle Click-Through Lock\n" +
                "- F8: Cycle Neon Color\n" +
                "- F9: Cycle Pattern\n\n" +
                "Created by whiz kid",
                "🎯 CrosshairWhiz v2.0 Studio\n" +
                "Σχεδιάστηκε & Αναπτύχθηκε από τον whiz kid\n\n" +
                "Επαγγελματικό Gaming Crosshair Overlay για PC Games (RedM, CS2, Valorant, FiveM, COD, Apex, Fortnite).\n\n" +
                "- F6: Εμφάνιση / Απόκρυψη\n" +
                "- F7: Κλείδωμα Click-Through\n" +
                "- F8: Αλλαγή Neon Χρώματος\n" +
                "- F9: Αλλαγή Σχεδίου Στόχαστρου\n\n" +
                "Created by whiz kid",
                "🎯 CrosshairWhiz v2.0 Studio\n" +
                "设计与开发：whiz kid\n\n" +
                "一款专业的原生 Windows 游戏准星叠加工具，适用于 PC 游戏（RedM、CS2、Valorant、FiveM、COD、Apex、Fortnite）。\n\n" +
                "- F6：显示 / 隐藏准星\n" +
                "- F7：切换点击穿透锁定\n" +
                "- F8：切换霓虹颜色\n" +
                "- F9：切换准星图案\n\n" +
                "作者：whiz kid"
            };

            // ---- Update notes dialog ----
            d["UpdateTitle"] = new[] { "🎯 CrosshairWhiz v2.0.0 — Ultimate Studio Edition", "", "🎯 CrosshairWhiz v2.0.0 — 终极设置版" };
            d["UpdateText"] = new[] {
                "🚀 Version v2.0.0 (Major Release)\n\n" +
                "🌟 New Features:\n" +
                "• 🎨 31 Vector Crosshair Patterns (Dots, Crosses, Chevrons, Rings, Triangles, Diamonds, Stars, Biohazard, Radar)!\n" +
                "• 🖼️ Visual Pattern Gallery Grid: 1-click visual selection gallery!\n" +
                "• 🎨 Custom Hex/RGB Color Picker: Select any exact color from spectrum!\n" +
                "• 🔄 0°-360° Rotation Angle Slider & Opacity Transparency Slider!\n" +
                "• 🎯 Directional Nudge Placement Pad (▲ ▼ ◄ ► 🎯) to position crosshair EXACTLY anywhere on screen!\n" +
                "• ⌨️ F9 Hotkey: Instant in-game pattern cycling!",
                "🚀 Έκδοση v2.0.0 (Major Release)\n\n" +
                "🌟 Νέα Χαρακτηριστικά:\n" +
                "• 🎨 31 Vector Σχήματα Στόχαστρου (Dots, Crosses, Chevrons, Rings, Triangles, Diamonds, Stars, Biohazard, Radar)!\n" +
                "• 🖼️ Visual Pattern Gallery Grid: Επιλογή σχεδίου με 1 κλικ μέσα από οπτική πινακοθήκη!\n" +
                "• 🎨 Custom Hex/RGB Color Picker: Επιλογή οποιουδήποτε χρώματος θέλετε!\n" +
                "• 🔄 0°-360° Rotation Angle Slider & Opacity Transparency Slider!\n" +
                "• 🎯 Direct Placement Pad (▲ ▼ ◄ ► 🎯) για τοποθέτηση του στόχαστρου ΑΚΡΙΒΩΣ εκεί που θέλετε στην οθόνη!\n" +
                "• ⌨️ F9 Hotkey: Εναλλαγή σχεδίων (Pattern Cycle) ακαριαία μέσα στο παιχνίδι!",
                "🚀 版本 v2.0.0（重要更新）\n\n" +
                "🌟 新功能：\n" +
                "• 🎨 31 种矢量准星图案（圆点、十字、箭头、圆环、三角、菱形、星形、生化标志、雷达）！\n" +
                "• 🖼️ 可视化图案库：单击即可选择准星样式！\n" +
                "• 🎨 自定义十六进制 / RGB 取色器：从色谱中选择任意颜色！\n" +
                "• 🔄 0°–360° 旋转角度滑块与不透明度滑块！\n" +
                "• 方向微调面板：将准星精确放到屏幕上的任意位置！\n" +
                "• ⌨️ F9 热键：在游戏中即时切换准星图案！"
            };

            return d;
        }

        /// <summary>
        /// Microsoft YaHei UI (the Windows Simplified Chinese UI font) has no glyphs for
        /// most emoji/symbols, and WinForms labels do not perform font fallback for them.
        /// For the Chinese UI those decorative characters are removed so nothing renders as
        /// an empty box; the Chinese wording itself is unchanged.
        /// </summary>
        public static string CleanForChineseFont(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(text.Length);
            foreach (char c in text)
            {
                int code = c;
                bool decorative =
                    (code >= 0xD800 && code <= 0xDFFF) ||     // UTF-16 surrogates: every emoji is stored as a surrogate pair
                    (code >= 0x1F000 && code <= 0x1FAFF) ||   // emoji (if ever stored as a single code point)
                    (code >= 0x2600 && code <= 0x27BF) ||     // misc symbols & dingbats: ⚡⚙✔✖❌ etc.
                    code == 0xFE0F ||                         // emoji variation selector
                    code == 0x2139 ||                         // information symbol
                    code == 0x200D;                           // zero-width joiner
                if (decorative) continue;
                sb.Append(c);
            }
            string[] lines = sb.ToString().Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = System.Text.RegularExpressions.Regex.Replace(lines[i], " {2,}", " ").Trim();
            }
            return string.Join("\n", lines);
        }

        public static string GetString(string key)
        {
            string[] values;
            if (!Strings.TryGetValue(key, out values)) return key;

            int index = _currentLanguage == Chinese ? 2 : (_currentLanguage == Greek ? 1 : 0);
            string value = values[index];
            if (string.IsNullOrEmpty(value)) value = values[0];
            if (_currentLanguage == Chinese) value = CleanForChineseFont(value);
            return value;
        }

        public static string Format(string key, params object[] args)
        {
            return string.Format(GetString(key), args);
        }

        public static bool HasKey(string key)
        {
            return Strings.ContainsKey(key);
        }

        public static IEnumerable<string> Keys
        {
            get { return Strings.Keys; }
        }

        /// <summary>Localized display name for a vector pattern (Chinese only; others keep enum names).</summary>
        public static string GetCrosshairName(CrosshairType type)
        {
            if (_currentLanguage != Chinese) return type.ToString();
            switch (type)
            {
                case CrosshairType.Dot: return "圆点";
                case CrosshairType.GlowDot: return "光晕圆点";
                case CrosshairType.HollowCircle: return "空心圆环";
                case CrosshairType.CircleDot: return "圆环准星";
                case CrosshairType.DoubleCircle: return "双圆环";
                case CrosshairType.ClassicCross: return "经典十字";
                case CrosshairType.CrossDot: return "十字圆点";
                case CrosshairType.GapCross: return "间隙十字";
                case CrosshairType.TShape: return "T 形准星";
                case CrosshairType.ChevronUp: return "上箭头";
                case CrosshairType.ChevronDouble: return "双箭头";
                case CrosshairType.ChevronDown: return "下箭头";
                case CrosshairType.Triangle: return "三角形";
                case CrosshairType.Diamond: return "菱形";
                case CrosshairType.DiamondDot: return "菱形圆点";
                case CrosshairType.VectorX: return "叉形准星";
                case CrosshairType.VectorXDot: return "叉形圆点";
                case CrosshairType.Star4: return "四角星";
                case CrosshairType.Box: return "方框";
                case CrosshairType.BoxDot: return "方框圆点";
                case CrosshairType.TargetLock: return "目标锁定";
                case CrosshairType.Biohazard: return "生化标志";
                case CrosshairType.NeedleCross: return "细针十字";
                case CrosshairType.CircleArcs: return "圆弧准星";
                case CrosshairType.CrossArcs: return "十字弧线";
                case CrosshairType.DotArcs: return "点状弧线";
                case CrosshairType.ChevronLeftRight: return "左右箭头";
                case CrosshairType.DoubleDot: return "双点";
                case CrosshairType.TripleDot: return "三点";
                case CrosshairType.HeavyCross: return "粗十字";
                case CrosshairType.RadarCross: return "雷达十字";
                default: return type.ToString();
            }
        }

        private static readonly string[] ChineseThemeNames = new[]
        {
            "🔴 RedM 战术红点",
            "🟩 CS2 竞技绿十字",
            "🔵 Valorant 职业青色十字",
            "🟡 FiveM 黄色圆环与圆点",
            "🟣 Apex 紫色 V 形箭头",
            "💖 赛博朋克粉色菱形",
            "🟠 CoD 狙击手雷达镜",
            "⚪ Fortnite 简洁白色 T 形",
            "☣️ 生化危机荧光绿",
            "⚡ 目标锁定青色方框"
        };

        /// <summary>Localized name for a preset theme (Chinese only; others keep the built-in English names).</summary>
        public static string GetThemeName(int index, string fallbackName)
        {
            if (_currentLanguage == Chinese && index >= 0 && index < ChineseThemeNames.Length)
            {
                return CleanForChineseFont(ChineseThemeNames[index]);
            }
            return fallbackName;
        }
    }
}
