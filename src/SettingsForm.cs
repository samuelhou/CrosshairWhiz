using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace CrosshairWhiz
{
    public class SettingsForm : Form
    {
        private AppSettings currentSettings;
        private Action<AppSettings> onSettingsChanged;

        private TabControl tabControl;
        private TabPage tabThemes;
        private TabPage tabGallery;
        private TabPage tabCustomImage;
        private TabPage tabStyle;
        private TabPage tabPosition;
        private TabPage tabHotkeys;
        private TabPage tabGeneral;

        // Custom Image Tab Controls
        private CheckBox chkUseCustomImage;
        private Button btnBrowseCustomImage;
        private TextBox txtCustomImagePath;
        private Label lblImageScale;
        private TrackBar trackImageScale;
        private Label lblImageScaleVal;
        private PictureBox picCustomPreview;

        // Themes Tab Controls
        private FlowLayoutPanel flowThemes;

        // Gallery Tab Controls
        private FlowLayoutPanel flowGallery;

        // Style Tab Controls
        private Label lblColor;
        private Button btnPickCustomColor;
        private FlowLayoutPanel flowColors;
        private Label lblSize;
        private TrackBar trackSize;
        private Label lblSizeVal;
        private Label lblThickness;
        private TrackBar trackThickness;
        private Label lblThicknessVal;
        private Label lblGap;
        private TrackBar trackGap;
        private Label lblGapVal;
        private Label lblOpacity;
        private TrackBar trackOpacity;
        private Label lblOpacityVal;
        private Label lblRotation;
        private TrackBar trackRotation;
        private Label lblRotationVal;
        private CheckBox chkOutline;

        // Position Tab Controls
        private Label lblMonitor;
        private ComboBox comboMonitor;
        private Label lblOffsetX;
        private NumericUpDown numOffsetX;
        private Label lblOffsetY;
        private NumericUpDown numOffsetY;
        private Button btnNudgeUp;
        private Button btnNudgeDown;
        private Button btnNudgeLeft;
        private Button btnNudgeRight;
        private Button btnCenterScreen;

        // Live Preview Box
        private PictureBox picPreview;
        private Label lblPreviewHeader;

        // Hotkeys Tab Controls
        private Label lblToggleHotkey;
        private ComboBox comboToggleHotkey;
        private Label lblLockHotkey;
        private ComboBox comboLockHotkey;
        private Label lblColorCycleHotkey;
        private ComboBox comboColorCycleHotkey;
        private Label lblPatternCycleHotkey;
        private ComboBox comboPatternCycleHotkey;
        private CheckBox chkClickThrough;

        // General Tab Controls
        private Label lblLanguage;
        private ComboBox comboLanguage;

        // Bottom Buttons
        private Button btnReset;
        private Button btnApply;
        private Button btnClose;

        private bool updatingUi = false;

        /// <summary>Font used for all Studio text; the Chinese UI uses Microsoft YaHei UI for native glyphs.</summary>
        private static Font UiFont(float size, FontStyle style = FontStyle.Regular)
        {
            string family = (LanguageManager.CurrentLanguage == LanguageManager.Chinese) ? "Microsoft YaHei UI" : "Segoe UI";
            return new Font(family, size, style);
        }

        private void ApplyFonts()
        {
            string family = (LanguageManager.CurrentLanguage == LanguageManager.Chinese) ? "Microsoft YaHei UI" : "Segoe UI";
            ApplyFontsRecursive(this, family);
        }

        private static void ApplyFontsRecursive(Control parent, string family)
        {
            foreach (Control c in parent.Controls)
            {
                Font f = c.Font;
                if (f != null && (f.Name == "Segoe UI" || f.Name == "Microsoft YaHei UI") && f.Name != family)
                {
                    c.Font = new Font(family, f.Size, f.Style);
                }
                ApplyFontsRecursive(c, family);
            }
        }

        public SettingsForm(AppSettings settings, Action<AppSettings> onSettingsChanged)
        {
            this.currentSettings = settings;
            this.onSettingsChanged = onSettingsChanged;
            LanguageManager.CurrentLanguage = settings.Language ?? "en";

            this.Size = new Size(680, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(20, 22, 30);
            this.ForeColor = Color.White;
            this.Font = UiFont(9f);

            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            InitializeComponents();
            ApplyLanguage();
            BuildThemesTab();
            BuildGalleryGrid();
            UpdatePreview();
            UpdateCustomImagePreview();
        }

        private void InitializeComponents()
        {
            tabControl = new TabControl
            {
                Location = new Point(15, 15),
                Size = new Size(635, 430),
                Font = UiFont(9.5f)
            };

            tabThemes = new TabPage();
            tabGallery = new TabPage();
            tabCustomImage = new TabPage();
            tabStyle = new TabPage();
            tabPosition = new TabPage();
            tabHotkeys = new TabPage();
            tabGeneral = new TabPage();

            tabThemes.BackColor = Color.FromArgb(28, 30, 40);
            tabGallery.BackColor = Color.FromArgb(28, 30, 40);
            tabCustomImage.BackColor = Color.FromArgb(28, 30, 40);
            tabStyle.BackColor = Color.FromArgb(28, 30, 40);
            tabPosition.BackColor = Color.FromArgb(28, 30, 40);
            tabHotkeys.BackColor = Color.FromArgb(28, 30, 40);
            tabGeneral.BackColor = Color.FromArgb(28, 30, 40);

            tabControl.TabPages.Add(tabThemes);
            tabControl.TabPages.Add(tabGallery);
            tabControl.TabPages.Add(tabCustomImage);
            tabControl.TabPages.Add(tabStyle);
            tabControl.TabPages.Add(tabPosition);
            tabControl.TabPages.Add(tabHotkeys);
            tabControl.TabPages.Add(tabGeneral);

            this.Controls.Add(tabControl);

            // --- TAB 1: PRESET THEMES ---
            flowThemes = new FlowLayoutPanel { Location = new Point(10, 10), Size = new Size(610, 375), AutoScroll = true, BackColor = Color.FromArgb(22, 24, 32) };
            tabThemes.Controls.Add(flowThemes);

            // --- TAB 2: VISUAL PATTERN GALLERY ---
            flowGallery = new FlowLayoutPanel { Location = new Point(10, 10), Size = new Size(610, 375), AutoScroll = true, BackColor = Color.FromArgb(22, 24, 32) };
            tabGallery.Controls.Add(flowGallery);

            // --- TAB 3: CUSTOM IMAGE IMPORT ---
            chkUseCustomImage = new CheckBox
            {
                Location = new Point(20, 20),
                Size = new Size(580, 25),
                Checked = currentSettings.UseCustomImage,
                Font = UiFont(10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 210, 255)
            };
            chkUseCustomImage.CheckedChanged += (s, e) => { NotifyLiveChange(); UpdateCustomImagePreview(); UpdatePreview(); };
            tabCustomImage.Controls.Add(chkUseCustomImage);

            txtCustomImagePath = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(410, 26),
                Text = currentSettings.CustomImagePath,
                BackColor = Color.FromArgb(42, 45, 58),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            tabCustomImage.Controls.Add(txtCustomImagePath);

            btnBrowseCustomImage = new Button
            {
                Location = new Point(440, 58),
                Size = new Size(160, 30),
                BackColor = Color.FromArgb(0, 140, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UiFont(9.5f, FontStyle.Bold)
            };
            btnBrowseCustomImage.Click += BtnBrowseCustomImage_Click;
            tabCustomImage.Controls.Add(btnBrowseCustomImage);

            lblImageScale = new Label { Location = new Point(20, 115), Size = new Size(180, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabCustomImage.Controls.Add(lblImageScale);

            trackImageScale = new TrackBar { Location = new Point(200, 112), Size = new Size(230, 30), Minimum = 10, Maximum = 400, Value = Math.Min(Math.Max(currentSettings.CustomImageScale, 10), 400) };
            lblImageScaleVal = new Label { Location = new Point(440, 115), Size = new Size(60, 22), Text = trackImageScale.Value + "%", ForeColor = Color.FromArgb(0, 210, 255) };
            trackImageScale.ValueChanged += (s, e) => { lblImageScaleVal.Text = trackImageScale.Value + "%"; NotifyLiveChange(); UpdateCustomImagePreview(); UpdatePreview(); };
            tabCustomImage.Controls.Add(trackImageScale); tabCustomImage.Controls.Add(lblImageScaleVal);

            picCustomPreview = new PictureBox
            {
                Location = new Point(200, 165),
                Size = new Size(200, 200),
                BackColor = Color.FromArgb(12, 14, 20),
                BorderStyle = BorderStyle.FixedSingle
            };
            picCustomPreview.Paint += PicCustomPreview_Paint;
            tabCustomImage.Controls.Add(picCustomPreview);

            // --- TAB 4: STYLE & GEOMETRY ---
            lblColor = new Label { Location = new Point(15, 15), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblColor);

            flowColors = new FlowLayoutPanel { Location = new Point(180, 12), Size = new Size(240, 36) };
            string[] presetColors = new string[] { "#00FFFF", "#FF0055", "#00FF66", "#FFFF00", "#AA00FF", "#FFFFFF", "#FF1493", "#007AFF", "#FF8C00", "#000000" };
            foreach (string hex in presetColors)
            {
                Button btnC = new Button { Size = new Size(20, 20), BackColor = ColorTranslator.FromHtml(hex), FlatStyle = FlatStyle.Flat, Margin = new Padding(2) };
                btnC.FlatAppearance.BorderSize = 1;
                btnC.FlatAppearance.BorderColor = Color.White;
                btnC.Click += (s, e) => { currentSettings.HexColor = hex; NotifyLiveChange(); UpdatePreview(); };
                flowColors.Controls.Add(btnC);
            }
            tabStyle.Controls.Add(flowColors);

            btnPickCustomColor = new Button { Location = new Point(425, 12), Size = new Size(130, 28), Text = "🎨 Custom Color", BackColor = Color.FromArgb(50, 52, 65), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnPickCustomColor.Click += BtnPickCustomColor_Click;
            tabStyle.Controls.Add(btnPickCustomColor);

            // TrackBar Size
            lblSize = new Label { Location = new Point(15, 60), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblSize);
            trackSize = new TrackBar { Location = new Point(180, 57), Size = new Size(180, 30), Minimum = 4, Maximum = 64, Value = Math.Min(Math.Max(currentSettings.Size, 4), 64) };
            lblSizeVal = new Label { Location = new Point(365, 60), Size = new Size(40, 22), Text = trackSize.Value.ToString(), ForeColor = Color.FromArgb(0, 210, 255) };
            trackSize.ValueChanged += (s, e) => { lblSizeVal.Text = trackSize.Value.ToString(); NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(trackSize); tabStyle.Controls.Add(lblSizeVal);

            // TrackBar Thickness
            lblThickness = new Label { Location = new Point(15, 100), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblThickness);
            trackThickness = new TrackBar { Location = new Point(180, 97), Size = new Size(180, 30), Minimum = 1, Maximum = 12, Value = Math.Min(Math.Max(currentSettings.Thickness, 1), 12) };
            lblThicknessVal = new Label { Location = new Point(365, 100), Size = new Size(40, 22), Text = trackThickness.Value.ToString(), ForeColor = Color.FromArgb(0, 210, 255) };
            trackThickness.ValueChanged += (s, e) => { lblThicknessVal.Text = trackThickness.Value.ToString(); NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(trackThickness); tabStyle.Controls.Add(lblThicknessVal);

            // TrackBar Gap
            lblGap = new Label { Location = new Point(15, 140), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblGap);
            trackGap = new TrackBar { Location = new Point(180, 137), Size = new Size(180, 30), Minimum = 0, Maximum = 30, Value = Math.Min(Math.Max(currentSettings.Gap, 0), 30) };
            lblGapVal = new Label { Location = new Point(365, 140), Size = new Size(40, 22), Text = trackGap.Value.ToString(), ForeColor = Color.FromArgb(0, 210, 255) };
            trackGap.ValueChanged += (s, e) => { lblGapVal.Text = trackGap.Value.ToString(); NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(trackGap); tabStyle.Controls.Add(lblGapVal);

            // TrackBar Opacity
            lblOpacity = new Label { Location = new Point(15, 180), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblOpacity);
            trackOpacity = new TrackBar { Location = new Point(180, 177), Size = new Size(180, 30), Minimum = 10, Maximum = 100, Value = Math.Min(Math.Max(currentSettings.OpacityPercent, 10), 100) };
            lblOpacityVal = new Label { Location = new Point(365, 180), Size = new Size(45, 22), Text = trackOpacity.Value + "%", ForeColor = Color.FromArgb(0, 210, 255) };
            trackOpacity.ValueChanged += (s, e) => { lblOpacityVal.Text = trackOpacity.Value + "%"; NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(trackOpacity); tabStyle.Controls.Add(lblOpacityVal);

            // TrackBar Rotation
            lblRotation = new Label { Location = new Point(15, 220), Size = new Size(160, 22), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabStyle.Controls.Add(lblRotation);
            trackRotation = new TrackBar { Location = new Point(180, 217), Size = new Size(180, 30), Minimum = 0, Maximum = 360, Value = Math.Min(Math.Max((int)currentSettings.RotationAngle, 0), 360) };
            lblRotationVal = new Label { Location = new Point(365, 220), Size = new Size(45, 22), Text = trackRotation.Value + "°", ForeColor = Color.FromArgb(0, 210, 255) };
            trackRotation.ValueChanged += (s, e) => { lblRotationVal.Text = trackRotation.Value + "°"; NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(trackRotation); tabStyle.Controls.Add(lblRotationVal);

            chkOutline = new CheckBox { Location = new Point(15, 265), Size = new Size(380, 24), Checked = currentSettings.ShowOutline, ForeColor = Color.Gainsboro };
            chkOutline.CheckedChanged += (s, e) => { NotifyLiveChange(); UpdatePreview(); };
            tabStyle.Controls.Add(chkOutline);

            // Live Preview PictureBox
            lblPreviewHeader = new Label { Location = new Point(425, 55), Size = new Size(180, 20), Text = "⚡ Live Canvas Preview", Font = UiFont(9f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 210, 255), TextAlign = ContentAlignment.MiddleCenter };
            tabStyle.Controls.Add(lblPreviewHeader);

            picPreview = new PictureBox { Location = new Point(425, 80), Size = new Size(180, 180), BackColor = Color.FromArgb(12, 14, 20), BorderStyle = BorderStyle.FixedSingle };
            picPreview.Paint += PicPreview_Paint;
            tabStyle.Controls.Add(picPreview);

            // --- TAB 5: POSITION & MONITOR SELECTION ---
            lblMonitor = new Label { Location = new Point(20, 20), Size = new Size(240, 25), TextAlign = ContentAlignment.MiddleLeft, Font = UiFont(9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 210, 255) };
            tabPosition.Controls.Add(lblMonitor);

            comboMonitor = new ComboBox { Location = new Point(270, 18), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            RebuildMonitorItems();
            if (currentSettings.TargetMonitorIndex >= 0 && currentSettings.TargetMonitorIndex < comboMonitor.Items.Count)
            {
                comboMonitor.SelectedIndex = currentSettings.TargetMonitorIndex;
            }
            else
            {
                comboMonitor.SelectedIndex = 0;
            }
            comboMonitor.SelectedIndexChanged += (s, e) => { NotifyLiveChange(); };
            tabPosition.Controls.Add(comboMonitor);

            lblOffsetX = new Label { Location = new Point(20, 65), Size = new Size(240, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabPosition.Controls.Add(lblOffsetX);
            numOffsetX = new NumericUpDown { Location = new Point(270, 62), Size = new Size(120, 25), Minimum = -1000, Maximum = 1000, Value = currentSettings.OffsetX, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            numOffsetX.ValueChanged += (s, e) => { NotifyLiveChange(); };
            tabPosition.Controls.Add(numOffsetX);

            lblOffsetY = new Label { Location = new Point(20, 105), Size = new Size(240, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabPosition.Controls.Add(lblOffsetY);
            numOffsetY = new NumericUpDown { Location = new Point(270, 102), Size = new Size(120, 25), Minimum = -1000, Maximum = 1000, Value = currentSettings.OffsetY, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            numOffsetY.ValueChanged += (s, e) => { NotifyLiveChange(); };
            tabPosition.Controls.Add(numOffsetY);

            // Directional Nudge Pad
            btnNudgeUp = new Button { Location = new Point(140, 150), Size = new Size(45, 40), Text = "▲", BackColor = Color.FromArgb(50, 52, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNudgeDown = new Button { Location = new Point(140, 240), Size = new Size(45, 40), Text = "▼", BackColor = Color.FromArgb(50, 52, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNudgeLeft = new Button { Location = new Point(90, 195), Size = new Size(45, 40), Text = "◄", BackColor = Color.FromArgb(50, 52, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNudgeRight = new Button { Location = new Point(190, 195), Size = new Size(45, 40), Text = "►", BackColor = Color.FromArgb(50, 52, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCenterScreen = new Button { Location = new Point(140, 195), Size = new Size(45, 40), Text = "🎯", BackColor = Color.FromArgb(0, 140, 220), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnNudgeUp.Click += (s, e) => { numOffsetY.Value = Math.Max(-1000, numOffsetY.Value - 1); };
            btnNudgeDown.Click += (s, e) => { numOffsetY.Value = Math.Min(1000, numOffsetY.Value + 1); };
            btnNudgeLeft.Click += (s, e) => { numOffsetX.Value = Math.Max(-1000, numOffsetX.Value - 1); };
            btnNudgeRight.Click += (s, e) => { numOffsetX.Value = Math.Min(1000, numOffsetX.Value + 1); };
            btnCenterScreen.Click += (s, e) => { numOffsetX.Value = 0; numOffsetY.Value = 0; };

            tabPosition.Controls.Add(btnNudgeUp); tabPosition.Controls.Add(btnNudgeDown);
            tabPosition.Controls.Add(btnNudgeLeft); tabPosition.Controls.Add(btnNudgeRight);
            tabPosition.Controls.Add(btnCenterScreen);

            // --- TAB 6: HOTKEYS & CONTROLS ---
            lblToggleHotkey = new Label { Location = new Point(20, 25), Size = new Size(250, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabHotkeys.Controls.Add(lblToggleHotkey);
            comboToggleHotkey = new ComboBox { Location = new Point(280, 22), Size = new Size(210, 26), DropDownStyle = ComboBoxStyle.DropDown, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            comboToggleHotkey.Items.AddRange(new object[] { "F6", "F9", "F10", "F5", "Ctrl + Shift + X", "Alt + X" });
            comboToggleHotkey.Text = currentSettings.ToggleHotkey;
            tabHotkeys.Controls.Add(comboToggleHotkey);

            lblLockHotkey = new Label { Location = new Point(20, 75), Size = new Size(250, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabHotkeys.Controls.Add(lblLockHotkey);
            comboLockHotkey = new ComboBox { Location = new Point(280, 72), Size = new Size(210, 26), DropDownStyle = ComboBoxStyle.DropDown, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            comboLockHotkey.Items.AddRange(new object[] { "F7", "F11", "Ctrl + Shift + C", "Alt + C" });
            comboLockHotkey.Text = currentSettings.LockHotkey;
            tabHotkeys.Controls.Add(comboLockHotkey);

            lblColorCycleHotkey = new Label { Location = new Point(20, 125), Size = new Size(250, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabHotkeys.Controls.Add(lblColorCycleHotkey);
            comboColorCycleHotkey = new ComboBox { Location = new Point(280, 122), Size = new Size(210, 26), DropDownStyle = ComboBoxStyle.DropDown, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            comboColorCycleHotkey.Items.AddRange(new object[] { "F8", "F12", "Ctrl + Shift + V" });
            comboColorCycleHotkey.Text = currentSettings.ColorCycleHotkey;
            tabHotkeys.Controls.Add(comboColorCycleHotkey);

            lblPatternCycleHotkey = new Label { Location = new Point(20, 175), Size = new Size(250, 25), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
            tabHotkeys.Controls.Add(lblPatternCycleHotkey);
            comboPatternCycleHotkey = new ComboBox { Location = new Point(280, 172), Size = new Size(210, 26), DropDownStyle = ComboBoxStyle.DropDown, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            comboPatternCycleHotkey.Items.AddRange(new object[] { "F9", "F10", "Ctrl + Shift + P" });
            comboPatternCycleHotkey.Text = currentSettings.PatternCycleHotkey;
            tabHotkeys.Controls.Add(comboPatternCycleHotkey);

            chkClickThrough = new CheckBox
            {
                Location = new Point(20, 230),
                Size = new Size(480, 25),
                Checked = currentSettings.IsClickThrough,
                ForeColor = Color.FromArgb(0, 210, 255),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            chkClickThrough.CheckedChanged += (s, e) => { NotifyLiveChange(); };
            tabHotkeys.Controls.Add(chkClickThrough);

            // --- TAB 7: GENERAL & LANGUAGE ---
            lblLanguage = new Label { Location = new Point(20, 30), Size = new Size(200, 25), TextAlign = ContentAlignment.MiddleLeft, Font = UiFont(9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 210, 255) };
            tabGeneral.Controls.Add(lblLanguage);

            comboLanguage = new ComboBox { Location = new Point(230, 27), Size = new Size(250, 26), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(42, 45, 58), ForeColor = Color.White };
            comboLanguage.Items.Add(LanguageManager.GetLanguageName(0));
            comboLanguage.Items.Add(LanguageManager.GetLanguageName(1));
            comboLanguage.Items.Add(LanguageManager.GetLanguageName(2));
            comboLanguage.SelectedIndex = LanguageManager.LanguageToIndex(currentSettings.Language);
            comboLanguage.SelectedIndexChanged += (s, e) =>
            {
                if (updatingUi) return;
                LanguageManager.CurrentLanguage = LanguageManager.LanguageFromIndex(comboLanguage.SelectedIndex);
                ApplyLanguage();
                // Let the tray menu, balloons and the running overlay follow immediately.
                NotifyLiveChange();
            };
            tabGeneral.Controls.Add(comboLanguage);

            // --- BOTTOM BUTTONS ---
            btnReset = new Button { Location = new Point(20, 465), Size = new Size(135, 34), BackColor = Color.FromArgb(140, 50, 50), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UiFont(9f) };
            btnReset.Click += BtnReset_Click;
            this.Controls.Add(btnReset);

            btnApply = new Button { Location = new Point(415, 465), Size = new Size(115, 34), BackColor = Color.FromArgb(0, 140, 220), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UiFont(9.5f, FontStyle.Bold) };
            btnApply.Click += BtnApply_Click;
            this.Controls.Add(btnApply);

            btnClose = new Button { Location = new Point(540, 465), Size = new Size(110, 34), BackColor = Color.FromArgb(60, 62, 72), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UiFont(9.5f) };
            btnClose.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnClose);
        }

        private void BtnBrowseCustomImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = LanguageManager.GetString("DlgImageFilter");
                ofd.Title = LanguageManager.GetString("DlgSelectImageTitle");
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtCustomImagePath.Text = ofd.FileName;
                    chkUseCustomImage.Checked = true;
                    NotifyLiveChange();
                    UpdateCustomImagePreview();
                    UpdatePreview();
                }
            }
        }

        private void UpdateCustomImagePreview()
        {
            if (picCustomPreview != null) picCustomPreview.Invalidate();
        }

        private void PicCustomPreview_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            string path = txtCustomImagePath.Text.Trim();
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                try
                {
                    using (Image img = Image.FromFile(path))
                    {
                        float scale = trackImageScale.Value / 100.0f;
                        int drawW = (int)(img.Width * scale);
                        int drawH = (int)(img.Height * scale);

                        int cx = picCustomPreview.Width / 2;
                        int cy = picCustomPreview.Height / 2;
                        Rectangle destRect = new Rectangle(cx - drawW / 2, cy - drawH / 2, drawW, drawH);

                        g.DrawImage(img, destRect);
                        return;
                    }
                }
                catch { }
            }

            string noImgTxt = LanguageManager.GetString("NoImageSelected");
            using (Font f = UiFont(8.5f, FontStyle.Italic))
            using (Brush b = new SolidBrush(Color.Gray))
            {
                SizeF sz = g.MeasureString(noImgTxt, f);
                g.DrawString(noImgTxt, f, b, (picCustomPreview.Width - sz.Width) / 2, (picCustomPreview.Height - sz.Height) / 2);
            }
        }

        private struct PresetTheme
        {
            public string Name;
            public CrosshairType Type;
            public string HexColor;
            public int Size;
            public int Thickness;
            public int Gap;
            public bool Outline;

            public PresetTheme(string name, CrosshairType type, string hex, int sz, int th, int gp, bool outl)
            {
                Name = name; Type = type; HexColor = hex; Size = sz; Thickness = th; Gap = gp; Outline = outl;
            }
        }

        private void BuildThemesTab()
        {
            flowThemes.Controls.Clear();

            PresetTheme[] themes = new PresetTheme[]
            {
                new PresetTheme("🔴 RedM Tactical Red Dot", CrosshairType.Dot, "#FF0055", 10, 3, 0, true),
                new PresetTheme("🟩 CS2 Competitive Green Cross", CrosshairType.ClassicCross, "#00FF66", 14, 2, 4, true),
                new PresetTheme("🔵 Valorant Pro Cyan Cross", CrosshairType.CrossDot, "#00FFFF", 12, 2, 3, true),
                new PresetTheme("🟡 FiveM Yellow Ring & Dot", CrosshairType.CircleDot, "#FFFF00", 16, 2, 6, true),
                new PresetTheme("🟣 Apex Purple Chevron Arrow", CrosshairType.ChevronUp, "#AA00FF", 18, 3, 4, true),
                new PresetTheme("💖 Cyberpunk Pink Diamond", CrosshairType.DiamondDot, "#FF1493", 15, 2, 5, true),
                new PresetTheme("🟠 CoD Sniper Radar Scope", CrosshairType.RadarCross, "#FF8C00", 22, 2, 8, true),
                new PresetTheme("⚪ Fortnite Clean White T-Shape", CrosshairType.TShape, "#FFFFFF", 14, 2, 4, true),
                new PresetTheme("☣️ Biohazard Toxic Green", CrosshairType.Biohazard, "#39FF14", 20, 2, 6, true),
                new PresetTheme("⚡ Target Lock Cyan Bracket", CrosshairType.TargetLock, "#00E5FF", 18, 2, 8, true)
            };

            for (int themeIndex = 0; themeIndex < themes.Length; themeIndex++)
            {
                PresetTheme t = themes[themeIndex];
                Button btnT = new Button
                {
                    Size = new Size(185, 110),
                    BackColor = Color.FromArgb(35, 38, 52),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(6)
                };
                btnT.FlatAppearance.BorderSize = 1;
                btnT.FlatAppearance.BorderColor = Color.FromArgb(60, 65, 85);

                Bitmap bmp = new Bitmap(185, 75);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    CrosshairRenderer.Render(g, new Point(92, 37), t.Type, ColorTranslator.FromHtml(t.HexColor), t.Size, t.Thickness, t.Gap, t.Outline, Color.Black, 100, 0);
                }

                btnT.Image = bmp;
                btnT.ImageAlign = ContentAlignment.TopCenter;
                btnT.Text = LanguageManager.GetThemeName(themeIndex, t.Name);
                btnT.TextAlign = ContentAlignment.BottomCenter;
                btnT.Font = UiFont(8f, FontStyle.Bold);
                btnT.ForeColor = Color.White;

                PresetTheme capturedTheme = t;
                btnT.Click += (s, e) =>
                {
                    currentSettings.UseCustomImage = false;
                    chkUseCustomImage.Checked = false;
                    currentSettings.Type = capturedTheme.Type;
                    currentSettings.HexColor = capturedTheme.HexColor;
                    currentSettings.Size = capturedTheme.Size;
                    currentSettings.Thickness = capturedTheme.Thickness;
                    currentSettings.Gap = capturedTheme.Gap;
                    currentSettings.ShowOutline = capturedTheme.Outline;

                    trackSize.Value = capturedTheme.Size;
                    trackThickness.Value = capturedTheme.Thickness;
                    trackGap.Value = capturedTheme.Gap;
                    chkOutline.Checked = capturedTheme.Outline;

                    BuildGalleryGrid();
                    NotifyLiveChange();
                    UpdatePreview();
                };

                flowThemes.Controls.Add(btnT);
            }
        }

        private void BuildGalleryGrid()
        {
            flowGallery.Controls.Clear();
            foreach (CrosshairType cType in Enum.GetValues(typeof(CrosshairType)))
            {
                Button btnP = new Button
                {
                    Size = new Size(108, 95),
                    BackColor = (!currentSettings.UseCustomImage && currentSettings.Type == cType) ? Color.FromArgb(0, 140, 220) : Color.FromArgb(35, 38, 50),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(5)
                };
                btnP.FlatAppearance.BorderSize = 1;
                btnP.FlatAppearance.BorderColor = Color.FromArgb(60, 65, 80);

                Bitmap btnBmp = new Bitmap(108, 70);
                using (Graphics g = Graphics.FromImage(btnBmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    CrosshairRenderer.Render(g, new Point(54, 35), cType, Color.Cyan, 12, 2, 4, true, Color.Black, 100, 0);
                }

                btnP.Image = btnBmp;
                btnP.ImageAlign = ContentAlignment.TopCenter;
                btnP.Text = LanguageManager.GetCrosshairName(cType);
                btnP.TextAlign = ContentAlignment.BottomCenter;
                btnP.Font = UiFont(7.5f, FontStyle.Bold);
                btnP.ForeColor = Color.White;

                CrosshairType capturedType = cType;
                btnP.Click += (s, e) =>
                {
                    currentSettings.UseCustomImage = false;
                    chkUseCustomImage.Checked = false;
                    currentSettings.Type = capturedType;
                    BuildGalleryGrid();
                    NotifyLiveChange();
                    UpdatePreview();
                };

                flowGallery.Controls.Add(btnP);
            }
        }

        private void BtnPickCustomColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = currentSettings.GetColor();
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    currentSettings.HexColor = ColorTranslator.ToHtml(cd.Color);
                    NotifyLiveChange();
                    UpdatePreview();
                }
            }
        }

        private void UpdatePreview()
        {
            if (picPreview != null) picPreview.Invalidate();
        }

        private void PicPreview_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point center = new Point(picPreview.Width / 2, picPreview.Height / 2);

            CrosshairRenderer.Render(
                g,
                center,
                currentSettings.Type,
                currentSettings.GetColor(),
                trackSize.Value,
                trackThickness.Value,
                trackGap.Value,
                chkOutline.Checked,
                Color.Black,
                trackOpacity.Value,
                trackRotation.Value
            );
        }

        private void NotifyLiveChange()
        {
            if (updatingUi || onSettingsChanged == null) return;

            ReadCurrentControls();
            onSettingsChanged.Invoke(currentSettings);
        }

        private void ReadCurrentControls()
        {
            currentSettings.Language = LanguageManager.LanguageFromIndex(comboLanguage.SelectedIndex);
            currentSettings.UseCustomImage = chkUseCustomImage.Checked;
            currentSettings.CustomImagePath = txtCustomImagePath.Text.Trim();
            currentSettings.CustomImageScale = trackImageScale.Value;

            currentSettings.TargetMonitorIndex = comboMonitor.SelectedIndex;

            currentSettings.Size = trackSize.Value;
            currentSettings.Thickness = trackThickness.Value;
            currentSettings.Gap = trackGap.Value;
            currentSettings.OpacityPercent = trackOpacity.Value;
            currentSettings.RotationAngle = trackRotation.Value;
            currentSettings.ShowOutline = chkOutline.Checked;

            currentSettings.ToggleHotkey = !string.IsNullOrEmpty(comboToggleHotkey.Text) ? comboToggleHotkey.Text.Trim() : "F6";
            currentSettings.LockHotkey = !string.IsNullOrEmpty(comboLockHotkey.Text) ? comboLockHotkey.Text.Trim() : "F7";
            currentSettings.ColorCycleHotkey = !string.IsNullOrEmpty(comboColorCycleHotkey.Text) ? comboColorCycleHotkey.Text.Trim() : "F8";
            currentSettings.PatternCycleHotkey = !string.IsNullOrEmpty(comboPatternCycleHotkey.Text) ? comboPatternCycleHotkey.Text.Trim() : "F9";
            currentSettings.IsClickThrough = chkClickThrough.Checked;

            currentSettings.OffsetX = (int)numOffsetX.Value;
            currentSettings.OffsetY = (int)numOffsetY.Value;
        }

        private void RebuildMonitorItems()
        {
            int previous = comboMonitor.SelectedIndex;
            comboMonitor.Items.Clear();
            Screen[] screens = Screen.AllScreens;
            for (int i = 0; i < screens.Length; i++)
            {
                string isPrimary = screens[i].Primary ? LanguageManager.GetString("MonitorPrimary") : "";
                comboMonitor.Items.Add(LanguageManager.Format("MonitorItem", i + 1, screens[i].Bounds.Width, screens[i].Bounds.Height, isPrimary));
            }
            if (previous >= 0 && previous < comboMonitor.Items.Count) comboMonitor.SelectedIndex = previous;
            else if (comboMonitor.Items.Count > 0) comboMonitor.SelectedIndex = 0;
        }

        /// <summary>Applies the current language to every visible Studio control without touching the user's settings.</summary>
        private void ApplyLanguage()
        {
            updatingUi = true;
            try
            {
                string lang = LanguageManager.CurrentLanguage;
                string family = (lang == LanguageManager.Chinese) ? "Microsoft YaHei UI" : "Segoe UI";
                this.Font = new Font(family, 9f);

                this.Text = LanguageManager.GetString("StudioTitle");
                tabThemes.Text = LanguageManager.GetString("TabThemes");
                tabGallery.Text = LanguageManager.GetString("TabGallery");
                tabCustomImage.Text = LanguageManager.GetString("TabCustomImage");
                tabStyle.Text = LanguageManager.GetString("TabStyle");
                tabPosition.Text = LanguageManager.GetString("TabPosition");
                tabHotkeys.Text = LanguageManager.GetString("TabHotkeys");
                tabGeneral.Text = LanguageManager.GetString("TabGeneral");

                lblMonitor.Text = LanguageManager.GetString("MonitorLabel");
                RebuildMonitorItems();

                // "🎯" is not in Microsoft YaHei UI; use a symbol that font really has.
                btnCenterScreen.Text = (lang == LanguageManager.Chinese) ? "◎" : "🎯";

                chkUseCustomImage.Text = LanguageManager.GetString("UseCustomImageCheck");
                btnBrowseCustomImage.Text = LanguageManager.GetString("BrowseImage");
                lblImageScale.Text = LanguageManager.GetString("ImageScaleLabel");

                lblColor.Text = LanguageManager.GetString("ColorLabel");
                btnPickCustomColor.Text = LanguageManager.GetString("BtnCustomColor");
                lblSize.Text = LanguageManager.GetString("SizeLabel");
                lblThickness.Text = LanguageManager.GetString("ThicknessLabel");
                lblGap.Text = LanguageManager.GetString("GapLabel");
                lblOpacity.Text = LanguageManager.GetString("OpacityLabel");
                lblRotation.Text = LanguageManager.GetString("RotationLabel");
                chkOutline.Text = LanguageManager.GetString("OutlineCheck");
                lblPreviewHeader.Text = LanguageManager.GetString("PreviewHeader");

                lblToggleHotkey.Text = LanguageManager.GetString("ToggleHotkeyLabel");
                lblLockHotkey.Text = LanguageManager.GetString("LockHotkeyLabel");
                lblColorCycleHotkey.Text = LanguageManager.GetString("ColorCycleLabel");
                lblPatternCycleHotkey.Text = LanguageManager.GetString("PatternCycleLabel");
                chkClickThrough.Text = LanguageManager.GetString("ClickThroughCheck");

                lblLanguage.Text = LanguageManager.GetString("LanguageLabel");
                lblOffsetX.Text = LanguageManager.GetString("OffsetXLabel");
                lblOffsetY.Text = LanguageManager.GetString("OffsetYLabel");

                btnReset.Text = LanguageManager.GetString("BtnReset");
                btnApply.Text = LanguageManager.GetString("BtnApply");
                btnClose.Text = LanguageManager.GetString("BtnClose");

                // Make sure the language selector shows the active language (it may have been changed from outside).
                int languageIndex = LanguageManager.LanguageToIndex(lang);
                if (comboLanguage.SelectedIndex != languageIndex) comboLanguage.SelectedIndex = languageIndex;

                // Re-label pattern gallery and preset themes in the new language.
                ApplyFonts();
                RebuildPatternGalleryTexts();
                RebuildThemeTexts();
                UpdateCustomImagePreview();
            }
            finally
            {
                updatingUi = false;
            }
        }

        private void RebuildPatternGalleryTexts()
        {
            if (flowGallery == null) return;
            int i = 0;
            foreach (CrosshairType cType in Enum.GetValues(typeof(CrosshairType)))
            {
                if (i < flowGallery.Controls.Count && flowGallery.Controls[i] is Button)
                {
                    flowGallery.Controls[i].Text = LanguageManager.GetCrosshairName(cType);
                }
                i++;
            }
        }

        private void RebuildThemeTexts()
        {
            if (flowThemes == null) return;
            string[] originalNames = new[]
            {
                "🔴 RedM Tactical Red Dot", "🟩 CS2 Competitive Green Cross", "🔵 Valorant Pro Cyan Cross",
                "🟡 FiveM Yellow Ring & Dot", "🟣 Apex Purple Chevron Arrow", "💖 Cyberpunk Pink Diamond",
                "🟠 CoD Sniper Radar Scope", "⚪ Fortnite Clean White T-Shape", "☣️ Biohazard Toxic Green",
                "⚡ Target Lock Cyan Bracket"
            };
            for (int i = 0; i < flowThemes.Controls.Count && i < originalNames.Length; i++)
            {
                flowThemes.Controls[i].Text = LanguageManager.GetThemeName(i, originalNames[i]);
            }
        }


        private void BtnReset_Click(object sender, EventArgs e)
        {
            AppSettings defaults = new AppSettings();
            currentSettings.Language = defaults.Language;
            currentSettings.Type = defaults.Type;
            currentSettings.HexColor = defaults.HexColor;
            currentSettings.Size = defaults.Size;
            currentSettings.Thickness = defaults.Thickness;
            currentSettings.Gap = defaults.Gap;
            currentSettings.OpacityPercent = defaults.OpacityPercent;
            currentSettings.RotationAngle = defaults.RotationAngle;
            currentSettings.ShowOutline = defaults.ShowOutline;
            currentSettings.UseCustomImage = defaults.UseCustomImage;
            currentSettings.CustomImagePath = defaults.CustomImagePath;
            currentSettings.CustomImageScale = defaults.CustomImageScale;
            currentSettings.TargetMonitorIndex = defaults.TargetMonitorIndex;
            currentSettings.IsClickThrough = defaults.IsClickThrough;
            currentSettings.ToggleHotkey = defaults.ToggleHotkey;
            currentSettings.LockHotkey = defaults.LockHotkey;
            currentSettings.ColorCycleHotkey = defaults.ColorCycleHotkey;
            currentSettings.PatternCycleHotkey = defaults.PatternCycleHotkey;
            currentSettings.OffsetX = defaults.OffsetX;
            currentSettings.OffsetY = defaults.OffsetY;

            // Language is a UI preference, not a crosshair setting: keep the language
            // the user picked even when restoring the other values to their defaults.
            string keepLanguage = LanguageManager.CurrentLanguage;
            LanguageManager.CurrentLanguage = keepLanguage;

            updatingUi = true;
            try
            {
                comboMonitor.SelectedIndex = 0;
                chkUseCustomImage.Checked = false;
                txtCustomImagePath.Text = "";
                trackImageScale.Value = 100;
                trackSize.Value = defaults.Size;
                trackThickness.Value = defaults.Thickness;
                trackGap.Value = defaults.Gap;
                trackOpacity.Value = defaults.OpacityPercent;
                trackRotation.Value = (int)defaults.RotationAngle;
                chkOutline.Checked = defaults.ShowOutline;
                chkClickThrough.Checked = defaults.IsClickThrough;
                comboToggleHotkey.Text = defaults.ToggleHotkey;
                comboLockHotkey.Text = defaults.LockHotkey;
                comboColorCycleHotkey.Text = defaults.ColorCycleHotkey;
                comboPatternCycleHotkey.Text = defaults.PatternCycleHotkey;
                numOffsetX.Value = defaults.OffsetX;
                numOffsetY.Value = defaults.OffsetY;
            }
            finally
            {
                updatingUi = false;
            }

            currentSettings.Language = keepLanguage;
            ApplyLanguage();
            BuildGalleryGrid();
            ApplyFonts();
            NotifyLiveChange();
            UpdateCustomImagePreview();
            UpdatePreview();
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            ReadCurrentControls();
            currentSettings.Save();
            NotifyLiveChange();
            this.Close();
        }
    }
}