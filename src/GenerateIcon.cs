using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace CrosshairWhiz
{
    class GenerateIcon
    {
        static void Main()
        {
            int size = 256;
            using (Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Draw dark circular backdrop
                    using (Brush bgBrush = new SolidBrush(Color.FromArgb(240, 15, 17, 24)))
                    {
                        g.FillEllipse(bgBrush, 8, 8, size - 16, size - 16);
                    }

                    // Outer neon cyan circle ring
                    using (Pen outerPen = new Pen(Color.FromArgb(0, 210, 255), 8))
                    {
                        g.DrawEllipse(outerPen, 24, 24, size - 48, size - 48);
                    }

                    // Inner neon red reticle ring
                    using (Pen innerPen = new Pen(Color.FromArgb(255, 0, 85), 6))
                    {
                        g.DrawEllipse(innerPen, 64, 64, size - 128, size - 128);
                    }

                    // Cross lines
                    int cx = size / 2;
                    int cy = size / 2;
                    int lineLen = 60;
                    int gap = 16;

                    using (Pen crossPen = new Pen(Color.White, 8))
                    {
                        // Top
                        g.DrawLine(crossPen, cx, cy - gap - lineLen, cx, cy - gap);
                        // Bottom
                        g.DrawLine(crossPen, cx, cy + gap, cx, cy + gap + lineLen);
                        // Left
                        g.DrawLine(crossPen, cx - gap - lineLen, cy, cx - gap, cy);
                        // Right
                        g.DrawLine(crossPen, cx + gap, cy, cx + gap + lineLen, cy);
                    }

                    // Center neon dot
                    using (Brush dotBrush = new SolidBrush(Color.FromArgb(0, 255, 170)))
                    {
                        g.FillEllipse(dotBrush, cx - 8, cy - 8, 16, 16);
                    }
                }

                string pngPath = "app.png";
                bmp.Save(pngPath, ImageFormat.Png);

                // Convert PNG to ICO
                using (Bitmap iconBmp = new Bitmap(bmp))
                {
                    IntPtr hIcon = iconBmp.GetHicon();
                    using (Icon icon = Icon.FromHandle(hIcon))
                    {
                        using (FileStream fs = new FileStream("app.ico", FileMode.Create))
                        {
                            icon.Save(fs);
                        }
                    }
                }
            }
            Console.WriteLine("Icon app.ico & app.png generated successfully!");
        }
    }
}
