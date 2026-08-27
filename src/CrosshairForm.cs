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
        private Point screenCenter;
        private Image cachedCustomImage = null;
        private string cachedImagePath = "";

        public CrosshairForm(AppSettings settings)
        {
            this.settings = settings;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Bounds = SystemInformation.VirtualScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;

            this.screenCenter = new Point(
                SystemInformation.VirtualScreen.Left + SystemInformation.VirtualScreen.Width / 2,
                SystemInformation.VirtualScreen.Top + SystemInformation.VirtualScreen.Height / 2
            );

            this.Load += (s, e) => ApplyClickThrough();
        }

        public void ApplySettings(AppSettings newSettings)
        {
            this.settings = newSettings;
            ApplyClickThrough();

            if (settings.CustomImagePath != cachedImagePath)
            {
                LoadCustomImage();
            }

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

            Point targetCenter = new Point(
                screenCenter.X + settings.OffsetX,
                screenCenter.Y + settings.OffsetY
            );

            if (settings.UseCustomImage && (cachedCustomImage != null || File.Exists(settings.CustomImagePath)))
            {
                if (cachedCustomImage == null) LoadCustomImage();

                if (cachedCustomImage != null)
                {
                    float scale = Math.Max(10, Math.Min(500, settings.CustomImageScale)) / 100.0f;
                    int drawW = (int)(cachedCustomImage.Width * scale);
                    int drawH = (int)(cachedCustomImage.Height * scale);

                    Rectangle destRect = new Rectangle(targetCenter.X - drawW / 2, targetCenter.Y - drawH / 2, drawW, drawH);

                    Matrix oldMat = g.Transform;
                    Matrix rotMat = g.Transform;
                    rotMat.RotateAt(settings.RotationAngle, targetCenter);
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
                targetCenter,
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
