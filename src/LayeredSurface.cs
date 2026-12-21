using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace CrosshairWhiz
{
    /// <summary>
    /// Off-screen 32-bit premultiplied ARGB surface that is composed onto a top-level
    /// window with UpdateLayeredWindow(), giving true per-pixel alpha transparency.
    /// This replaces colour-key (TransparencyKey) transparency, which cannot represent
    /// the partially transparent pixels produced by anti-aliased drawing.
    /// </summary>
    internal sealed class LayeredSurface : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RGBQUAD
        {
            public byte rgbBlue;
            public byte rgbGreen;
            public byte rgbRed;
            public byte rgbReserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public RGBQUAD bmiColors;
        }

        private const uint BI_RGB = 0;
        private const uint DIB_RGB_COLORS = 0;

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, uint usage, out IntPtr bits, IntPtr hSection, uint offset);

        private readonly int width;
        private readonly int height;
        private readonly Bitmap bitmap;
        private readonly Graphics graphics;
        private readonly byte[] pixelBuffer;
        private IntPtr dibSection;
        private IntPtr dibBits;

        public LayeredSurface(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException("width");

            this.width = width;
            this.height = height;

            // Format32bppPArgb stores colour channels already multiplied by alpha, which
            // is exactly the layout UpdateLayeredWindow expects with AC_SRC_ALPHA.
            this.bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
            this.graphics = Graphics.FromImage(this.bitmap);
            this.graphics.Clear(Color.Transparent);
            this.pixelBuffer = new byte[width * height * 4];

            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = width;
            bmi.bmiHeader.biHeight = -height; // top-down DIB
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = BI_RGB;

            this.dibSection = CreateDIBSection(IntPtr.Zero, ref bmi, DIB_RGB_COLORS, out this.dibBits, IntPtr.Zero, 0);
            if (this.dibSection == IntPtr.Zero)
            {
                int err = Marshal.GetLastWin32Error();
                this.graphics.Dispose();
                this.bitmap.Dispose();
                throw new Win32Exception(err);
            }
        }

        public Graphics Graphics { get { return this.graphics; } }

        /// <summary>Composes the current surface onto a WS_EX_LAYERED window at screen position (x, y).</summary>
        public void Present(IntPtr hwnd, int x, int y)
        {
            // Copy the premultiplied pixels into the DIB section used by GDI.
            BitmapData data = this.bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                int rowBytes = width * 4;
                for (int row = 0; row < height; row++)
                {
                    Marshal.Copy(new IntPtr(data.Scan0.ToInt64() + (long)row * data.Stride), this.pixelBuffer, row * rowBytes, rowBytes);
                }
            }
            finally
            {
                this.bitmap.UnlockBits(data);
            }
            Marshal.Copy(this.pixelBuffer, 0, this.dibBits, this.pixelBuffer.Length);

            IntPtr hdcScreen = Win32Api.GetDC(IntPtr.Zero);
            if (hdcScreen == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            IntPtr hdcMem = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;
            try
            {
                hdcMem = Win32Api.CreateCompatibleDC(hdcScreen);
                if (hdcMem == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                oldBitmap = Win32Api.SelectObject(hdcMem, this.dibSection);
                if (oldBitmap == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());

                Win32Api.POINT dst = new Win32Api.POINT(x, y);
                Win32Api.SIZE size = new Win32Api.SIZE(width, height);
                Win32Api.POINT src = new Win32Api.POINT(0, 0);
                Win32Api.BLENDFUNCTION blend = new Win32Api.BLENDFUNCTION();
                blend.BlendOp = Win32Api.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = Win32Api.AC_SRC_ALPHA;

                if (!Win32Api.UpdateLayeredWindow(hwnd, hdcScreen, ref dst, ref size, hdcMem, ref src, 0, ref blend, Win32Api.ULW_ALPHA))
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            }
            finally
            {
                if (hdcMem != IntPtr.Zero)
                {
                    if (oldBitmap != IntPtr.Zero) Win32Api.SelectObject(hdcMem, oldBitmap);
                    Win32Api.DeleteDC(hdcMem);
                }
                Win32Api.ReleaseDC(IntPtr.Zero, hdcScreen);
            }
        }

        public void Dispose()
        {
            this.graphics.Dispose();
            this.bitmap.Dispose();
            if (this.dibSection != IntPtr.Zero)
            {
                Win32Api.DeleteObject(this.dibSection);
                this.dibSection = IntPtr.Zero;
                this.dibBits = IntPtr.Zero;
            }
        }
    }
}
