using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace CrosshairWhiz
{
    public class CrosshairForm : Form
    {
        private AppSettings settings;
        private Image cachedCustomImage = null;
        private string cachedImagePath = "";
        private const int OVERLAY_BOX_SIZE = 400; // Compact overlay bounds to prevent DPI offset

        public CrosshairForm(AppSettings settings)
        {
            this.settings = settings;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;

            RecalculateOverlayBounds();

            this.Load += (s, e) => ApplyClickThrough();
        }

        private void RecalculateOverlayBounds()
        {
            Screen[] screens = Screen.AllScreens;
            Screen targetScreen = Screen.PrimaryScreen;

            if (settings.TargetMonitorIndex >= 0 && settings.TargetMonitorIndex < screens.Length)
            {
                targetScreen = screens[settings.TargetMonitorIndex];
            }

            Rectangle targetBounds = targetScreen.Bounds;

            // Center overlay box on target screen + offset
            int boxX = targetBounds.Left + (targetBounds.Width - OVERLAY_BOX_SIZE) / 2 + settings.OffsetX;
            int boxY = targetBounds.Top + (targetBounds.Height - OVERLAY_BOX_SIZE) / 2 + settings.OffsetY;

            this.Bounds = new Rectangle(boxX, boxY, OVERLAY_BOX_SIZE, OVERLAY_BOX_SIZE);
        }

        public void ApplySettings(AppSettings newSettings)
        {
            this.settings = newSettings;

            RecalculateOverlayBounds();
            ApplyClickThrough();

            if (settings.CustomImagePath != cachedImagePath)
            {
                LoadCustomImage();
            }

            this.TopMost = true;
            this.BringToFront();
            this.Invalidate();
        }

        private void LoadCustomImage()
        {
            if (cachedCustomImage != null)
            {
                cachedCustomImage.Dispose();
                cachedCustomImage = null;
            }

            cachedImagePath = settings.CustomImagePath;
            if (!string.IsNullOrEmpty(cachedImagePath) && File.Exists(cachedImagePath))
            {
                try
                {
                    using (Image img = Image.FromFile(cachedImagePath))
                    {
                        cachedCustomImage = new Bitmap(img);
                    }
                }
                catch
                {
                    cachedCustomImage = null;
                }
            }
        }

        public void ApplyClickThrough()
        {
            if (this.IsHandleCreated)
            {
                Win32Api.SetClickThrough(this.Handle, settings.IsClickThrough);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!settings.IsCrosshairVisible) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Reticle center is always dead center of the overlay box
            Point boxCenter = new Point(OVERLAY_BOX_SIZE / 2, OVERLAY_BOX_SIZE / 2);

            if (settings.UseCustomImage && (cachedCustomImage != null || File.Exists(settings.CustomImagePath)))
            {
                if (cachedCustomImage == null) LoadCustomImage();

                if (cachedCustomImage != null)
                {
                    float scale = Math.Max(10, Math.Min(500, settings.CustomImageScale)) / 100.0f;
                    int drawW = (int)(cachedCustomImage.Width * scale);
                    int drawH = (int)(cachedCustomImage.Height * scale);

                    Rectangle destRect = new Rectangle(boxCenter.X - drawW / 2, boxCenter.Y - drawH / 2, drawW, drawH);

                    Matrix oldMat = g.Transform;
                    Matrix rotMat = g.Transform;
                    rotMat.RotateAt(settings.RotationAngle, boxCenter);
                    g.Transform = rotMat;

                    float alpha = Math.Max(10, Math.Min(100, settings.OpacityPercent)) / 100.0f;
                    ColorMatrix cm = new ColorMatrix();
                    cm.Matrix33 = alpha;

                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm);
                        g.DrawImage(cachedCustomImage, destRect, 0, 0, cachedCustomImage.Width, cachedCustomImage.Height, GraphicsUnit.Pixel, ia);
                    }

                    g.Transform = oldMat;
                    base.OnPaint(e);
                    return;
                }
            }

            CrosshairRenderer.Render(
                g,
                boxCenter,
                settings.Type,
                settings.GetColor(),
                settings.Size,
                settings.Thickness,
                settings.Gap,
                settings.ShowOutline,
                settings.GetOutlineColor(),
                settings.OpacityPercent,
                settings.RotationAngle
            );

            base.OnPaint(e);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Win32Api.WS_EX_TOPMOST | Win32Api.WS_EX_LAYERED | Win32Api.WS_EX_TOOLWINDOW | Win32Api.WS_EX_NOACTIVATE;
                return cp;
            }
        }
    }
}
