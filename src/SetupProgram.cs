using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace CrosshairWhizSetup
{
    public class SetupForm : Form
    {
        private Button btnInstall;
        private Button btnUninstall;
        private Button btnClose;
        private Label lblStatus;
        private CheckBox chkAutoStart;
        private CheckBox chkDesktopShortcut;

        private string installDir;
        private string exePath;

        public SetupForm()
        {
            installDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CrosshairWhiz");
            exePath = Path.Combine(installDir, "CrosshairWhiz.exe");

            this.Text = "Setup - CrosshairWhiz by whiz kid";
            this.Size = new Size(520, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(24, 24, 28);
            this.ForeColor = Color.White;

            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Header
            Panel headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(520, 75),
                BackColor = Color.FromArgb(32, 33, 40)
            };

            Label lblTitle = new Label
            {
                Text = "🎯 CrosshairWhiz Installer",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                AutoSize = true
            };

            Label lblAuthor = new Label
            {
                Text = "Created by whiz kid",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.FromArgb(0, 210, 255),
                Location = new Point(22, 44),
                AutoSize = true
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblAuthor);
            this.Controls.Add(headerPanel);

            Label lblDesc = new Label
            {
                Text = "This setup wizard will install CrosshairWhiz on your computer.\n" +
                       "Destination: " + installDir,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.Gainsboro,
                Location = new Point(20, 95),
                Size = new Size(460, 45)
            };
            this.Controls.Add(lblDesc);

            chkAutoStart = new CheckBox
            {
                Text = "Automatically start CrosshairWhiz when Windows boots up",
                Checked = true,
                Location = new Point(20, 150),
                Size = new Size(460, 24),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.LightGray
            };
            this.Controls.Add(chkAutoStart);

            chkDesktopShortcut = new CheckBox
            {
                Text = "Create a Desktop shortcut",
                Checked = true,
                Location = new Point(20, 180),
                Size = new Size(460, 24),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.LightGray
            };
            this.Controls.Add(chkDesktopShortcut);

            lblStatus = new Label
            {
                Text = "Ready to install.",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 210, 255),
                Location = new Point(20, 225),
                Size = new Size(460, 30)
            };
            this.Controls.Add(lblStatus);

            btnInstall = new Button
            {
                Text = "🚀 Install Now",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(20, 275),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(0, 140, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnInstall.Click += BtnInstall_Click;
            this.Controls.Add(btnInstall);

            btnUninstall = new Button
            {
                Text = "🗑️ Uninstall",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(175, 275),
                Size = new Size(110, 38),
                BackColor = Color.FromArgb(180, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUninstall.Click += BtnUninstall_Click;
            this.Controls.Add(btnUninstall);

            btnClose = new Button
            {
                Text = "Close",
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(380, 275),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(60, 62, 72),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void BtnInstall_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Installing files...";
                this.Refresh();

                // Stop any running instance
                try
                {
                    foreach (var proc in System.Diagnostics.Process.GetProcessesByName("CrosshairWhiz"))
                    {
                        proc.Kill();
                    }
                }
                catch { }

                // Create directory
                if (!Directory.Exists(installDir))
                {
                    Directory.CreateDirectory(installDir);
                }

                // Copy or extract embedded CrosshairWhiz.exe
                bool installed = false;
                string sourceExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CrosshairWhiz.exe");
                if (File.Exists(sourceExe))
                {
                    try
                    {
                        File.Copy(sourceExe, exePath, true);
                        installed = true;
                    }
                    catch { }
                }

                if (!installed)
                {
                    Assembly asm = Assembly.GetExecutingAssembly();
                    using (Stream stream = asm.GetManifestResourceStream("CrosshairWhiz.exe"))
                    {
                        if (stream != null)
                        {
                            using (FileStream fs = new FileStream(exePath, FileMode.Create, FileAccess.Write))
                            {
                                byte[] buffer = new byte[8192];
                                int bytesRead;
                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    fs.Write(buffer, 0, bytesRead);
                                }
                                installed = true;
                            }
                        }
                    }
                }

                if (!File.Exists(exePath))
                {
                    throw new FileNotFoundException("CrosshairWhiz.exe binary could not be found or extracted.");
                }

                // Auto Start Registry
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        if (chkAutoStart.Checked)
                        {
                            key.SetValue("CrosshairWhiz", "\"" + exePath + "\"");
                        }
                        else
                        {
                            key.DeleteValue("CrosshairWhiz", false);
                        }
                    }
                }

                // Create Start Menu & Desktop Shortcuts using WScript Shell
                CreateShortcuts();

                // Register Uninstall entry in Windows Control Panel
                RegisterUninstaller();

                lblStatus.Text = "✅ Installation Complete! Launching app...";
                this.Refresh();

                // Launch installed application
                System.Diagnostics.Process.Start(exePath);

                MessageBox.Show(
                    "Installation Successful!\n\nCrosshairWhiz by whiz kid is now installed on your PC and active in your System Tray.\n\nPress F6 to toggle crosshair, F7 to lock, or F8 to cycle colors!",
                    "Installation Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Error: " + ex.Message;
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void CreateShortcuts()
        {
            try
            {
                Type shellType = Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8"));
                dynamic shell = Activator.CreateInstance(shellType);

                // Start Menu Shortcut
                string startMenuPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CrosshairWhiz by whiz kid.lnk");
                dynamic shortcut = shell.CreateShortcut(startMenuPath);
                shortcut.TargetPath = exePath;
                shortcut.WorkingDirectory = installDir;
                shortcut.Description = "CrosshairWhiz by whiz kid";
                shortcut.Save();

                // Desktop Shortcut
                if (chkDesktopShortcut.Checked)
                {
                    string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CrosshairWhiz.lnk");
                    dynamic dtShortcut = shell.CreateShortcut(desktopPath);
                    dtShortcut.TargetPath = exePath;
                    dtShortcut.WorkingDirectory = installDir;
                    dtShortcut.Description = "CrosshairWhiz by whiz kid";
                    dtShortcut.Save();
                }
            }
            catch { }
        }

        private void RegisterUninstaller()
        {
            try
            {
                string regPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\CrosshairWhiz";
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(regPath))
                {
                    if (key != null)
                    {
                        key.SetValue("DisplayName", "CrosshairWhiz by whiz kid");
                        key.SetValue("Publisher", "whiz kid");
                        key.SetValue("DisplayIcon", exePath);
                        key.SetValue("DisplayVersion", "1.0");
                        key.SetValue("InstallLocation", installDir);
                        key.SetValue("UninstallString", "\"" + Application.ExecutablePath + "\" /uninstall");
                    }
                }
            }
            catch { }
        }

        private void BtnUninstall_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Uninstalling...";
                this.Refresh();

                // Kill process
                try
                {
                    foreach (var proc in System.Diagnostics.Process.GetProcessesByName("CrosshairWhiz"))
                    {
                        proc.Kill();
                    }
                }
                catch { }

                // Remove Registry Run key
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null) key.DeleteValue("CrosshairWhiz", false);
                }

                // Remove Registry Uninstall key
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\CrosshairWhiz", false);

                // Remove Shortcuts
                string startMenuPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CrosshairWhiz by whiz kid.lnk");
                if (File.Exists(startMenuPath)) File.Delete(startMenuPath);

                string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CrosshairWhiz.lnk");
                if (File.Exists(desktopPath)) File.Delete(desktopPath);

                // Remove folder files
                if (Directory.Exists(installDir))
                {
                    try { Directory.Delete(installDir, true); } catch { }
                }

                lblStatus.Text = "✅ Uninstalled successfully.";
                MessageBox.Show("CrosshairWhiz by whiz kid has been uninstalled.", "Uninstalled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Error: " + ex.Message;
            }
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SetupForm form = new SetupForm();
            if (args.Length > 0 && args[0].Equals("/uninstall", StringComparison.OrdinalIgnoreCase))
            {
                form.BtnUninstall_Click(null, null);
                return;
            }

            Application.Run(form);
        }
    }
}
