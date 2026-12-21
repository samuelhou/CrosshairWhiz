using System;
using System.ComponentModel;
using System.Diagnostics;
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
        private LayeredSurface surface = null;
        private const int OVERLAY_BOX_SIZE = 400; // Compact overlay bounds to prevent DPI offset

        public CrosshairForm(AppSettings settings)
        {
            this.settings = settings;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;
            // The overlay is a per-pixel-alpha layered window (see RenderSurface).
            // BackColor / TransparencyKey must NOT be used: colour-key transparency
            // cannot represent the semi-transparent pixels created by anti-aliasing,
            // so the key colour (magenta) leaked into the crosshair edges.

            RecalculateOverlayBounds();

            this.Load += (s, e) => ApplyClickThrough();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyClickThrough();
            RenderSurface();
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

            if (settings.CustomImagePath != cachedImagePath)
            {
                LoadCustomImage();
            }

            RecalculateOverlayBounds();
            ApplyClickThrough();

            this.TopMost = true;
            this.BringToFront();
            RenderSurface();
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

        /// <summary>
        /// Draws the whole overlay into the off-screen ARGB surface and hands it to
        /// Windows with UpdateLayeredWindow. Alpha 0 is fully transparent, 255 fully
        /// opaque, and anti-aliased edges keep their fractional alpha.
        /// </summary>
        private void RenderSurface()
        {
            if (!this.IsHandleCreated || this.IsDisposed) return;

            if (surface == null)
            {
                surface = new LayeredSurface(OVERLAY_BOX_SIZE, OVERLAY_BOX_SIZE);
            }

            Graphics g = surface.Graphics;
            g.ResetTransform();
            g.Clear(Color.Transparent);

            if (settings.IsCrosshairVisible)
            {
                DrawCrosshair(g);
            }

            try
            {
                surface.Present(this.Handle, this.Left, this.Top);
            }
            catch (Win32Exception ex)
            {
                // Never let a composition hiccup take down the tray application.
                Debug.WriteLine("CrosshairWhiz: layered window update failed: " + ex.Message);
            }
        }

        private void DrawCrosshair(Graphics g)
        {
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
        }

        // The visible pixels come exclusively from UpdateLayeredWindow; ordinary
        // WM_PAINT/WM_ERASEBKGND painting must not touch the window.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (surface != null)
                {
                    surface.Dispose();
                    surface = null;
                }
                if (cachedCustomImage != null)
                {
                    cachedCustomImage.Dispose();
                    cachedCustomImage = null;
                }
            }
            base.Dispose(disposing);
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
