namespace CrosshairWhiz
{
    public static class LanguageManager
    {
        private static string _currentLanguage = "en";

        public static string CurrentLanguage
        {
            get { return _currentLanguage; }
            set { _currentLanguage = value; }
        }

        public static string GetString(string key)
        {
            bool isGreek = (_currentLanguage == "el");

            switch (key)
            {
                // Control Panel Title & Tabs
                case "StudioTitle":
                    return isGreek ? "🎯 CrosshairWhiz Studio - by whiz kid" : "🎯 CrosshairWhiz Studio - by whiz kid";
                case "TabStyle":
                    return isGreek ? "Στόχαστρο & Στυλ" : "Crosshair Style";
                case "TabHotkeys":
                    return isGreek ? "Πλήκτρα Συντόμευσης" : "Hotkeys & Controls";
                case "TabGeneral":
                    return isGreek ? "Γενικά & Γλώσσα" : "General & Language";

                // Style Controls
                case "TypeLabel":
                    return isGreek ? "Σχήμα Στόχαστρου:" : "Crosshair Pattern Type:";
                case "ColorLabel":
                    return isGreek ? "Χρώμα Στόχαστρου (Neon Preset):" : "Crosshair Neon Color Preset:";
                case "SizeLabel":
                    return isGreek ? "Μέγεθος (Size):" : "Crosshair Size (Radius):";
                case "ThicknessLabel":
                    return isGreek ? "Πάχος Γραμμής (Thickness):" : "Line Thickness (px):";
                case "GapLabel":
                    return isGreek ? "Κενό Κέντρου (Gap):" : "Center Gap (px):";
                case "OutlineCheck":
                    return isGreek ? "Εμφάνιση μαύρου περιγράμματος (Outline Shadow)" : "Show black contrast outline shadow";

                // Hotkey Controls
                case "ToggleHotkeyLabel":
                    return isGreek ? "Ενεργοποίηση / Απενεργοποίηση (Toggle On/Off):" : "Toggle Crosshair Visibility On/Off:";
                case "LockHotkeyLabel":
                    return isGreek ? "Κλείδωμα Click-Through (Game vs Edit):" : "Toggle Click-Through Lock Mode:";
                case "ColorCycleLabel":
                    return isGreek ? "Αλλαγή Χρώματος στο Παιχνίδι:" : "Cycle Neon Color In-Game:";
                case "ClickThroughCheck":
                    return isGreek ? "Ενεργοποίηση Click-Through (Το ποντίκι περνάει μέσα στο παιχνίδι)" : "Enable Click-Through Mode (Mouse clicks pass to game)";

                // General Controls
                case "LanguageLabel":
                    return isGreek ? "Γλώσσα / Language:" : "Language / Γλώσσα:";
                case "OffsetXLabel":
                    return isGreek ? "Οριζόντια Μετατόπιση X (Offset X):" : "Horizontal Center Offset X (px):";
                case "OffsetYLabel":
                    return isGreek ? "Κακόρυφη Μετατόπιση Y (Offset Y):" : "Vertical Center Offset Y (px):";

                // Buttons
                case "BtnApply":
                    return isGreek ? "🎯 Εφαρμογή" : "🎯 Apply & Lock";
                case "BtnReset":
                    return isGreek ? "🔄 Επαναφορά" : "🔄 Reset Defaults";
                case "BtnClose":
                    return isGreek ? "Έξοδος" : "Close Studio";

                // Tray Menu
                case "TrayHeader":
                    return "🎯 CrosshairWhiz — by whiz kid";
                case "TrayToggle":
                    return isGreek ? "🎯 Εμφάνιση / Απόκρυψη Στόχαστρου" : "🎯 Toggle Crosshair Visibility";
                case "TrayLock":
                    return isGreek ? "🔒 Κλείδωμα / Ξεκλείδωμα Click-Through" : "🔒 Toggle Click-Through Lock";
                case "TrayStudio":
                    return isGreek ? "⚙️ Crosshair Studio Ρυθμίσεις" : "⚙️ Open Crosshair Studio";
                case "TrayUpdates":
                    return isGreek ? "📜 Έκδοση & Νέα χαρακτηριστικά (v1.0)" : "📜 Version & Update Notes (v1.0)";
                case "TrayAbout":
                    return isGreek ? "ℹ️ Σχετικά με το CrosshairWhiz" : "ℹ️ About CrosshairWhiz";
                case "TrayExit":
                    return isGreek ? "❌ Έξοδος" : "❌ Exit";

                default:
                    return key;
            }
        }
    }
}
