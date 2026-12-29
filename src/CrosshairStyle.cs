using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CrosshairWhiz
{
    public enum CrosshairType
    {
        Dot,
        GlowDot,
        HollowCircle,
        CircleDot,
        DoubleCircle,
        ClassicCross,
        CrossDot,
        GapCross,
        TShape,
        ChevronUp,
        ChevronDouble,
        ChevronDown,
        Triangle,
        Diamond,
        DiamondDot,
        VectorX,
        VectorXDot,
        Star4,
        Box,
        BoxDot,
        TargetLock,
        Biohazard,
        NeedleCross,
        CircleArcs,
        CrossArcs,
        DotArcs,
        ChevronLeftRight,
        DoubleDot,
        TripleDot,
        HeavyCross,
        RadarCross
    }

    public static class CrosshairRenderer
    {
        /// <summary>
        /// Fills a circular dot whose centre is exactly (cx, cy). With gridCentred
        /// the bounds are fractional when the diameter is odd, so the dot is
        /// anti-aliased symmetrically around the centre; without it the original
        /// pixel-snapped integer bounds are kept.
        /// </summary>
        private static void FillDot(Graphics g, Brush brush, float cx, float cy, int diameter, bool gridCentred)
        {
            if (gridCentred)
                g.FillEllipse(brush, cx - diameter / 2f, cy - diameter / 2f, diameter, diameter);
            else
                g.FillEllipse(brush, cx - diameter / 2, cy - diameter / 2, diameter, diameter);
        }

        public static void Render(
            Graphics g,
            Point center,
            CrosshairType type,
            Color color,
            int size,
            int thickness,
            int gap,
            bool showOutline,
            Color outlineColor,
            int opacityPercent,
            float rotationDegrees)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // GDI+ offsets anti-aliased drawing by half a pixel by default, so a reticle
            // drawn around (200, 200) lands on the centre of pixel 200, which is 0.5 px
            // right and down of the screen centre. The overlay is 400x400, so its real
            // centre is the grid line between pixels 199 and 200. PixelOffsetMode.Half
            // puts even-width strokes and even-sized dots exactly on that line (crisp,
            // centred on the 2x2 pixel group). Odd-width strokes stay on the pixel grid:
            // they are crisp but inherently 0.5 px right/down, since an odd number of
            // pixels cannot be symmetric around a grid line.
            bool centerOnGridLine;
            if (type == CrosshairType.HeavyCross)
                centerOnGridLine = (Math.Max(thickness + 3, 5) % 2) == 0;
            else if (type == CrosshairType.Dot || type == CrosshairType.GlowDot ||
                     type == CrosshairType.DoubleDot || type == CrosshairType.TripleDot ||
                     type == CrosshairType.NeedleCross)
                centerOnGridLine = true; // filled-only reticles have no odd-width stroke to keep crisp
            else
                centerOnGridLine = (thickness % 2) == 0;

            g.PixelOffsetMode = centerOnGridLine ? PixelOffsetMode.Half : PixelOffsetMode.Default;

            int alpha = (int)(255 * (Math.Max(10, Math.Min(100, opacityPercent)) / 100.0f));
            Color mainColor = Color.FromArgb(alpha, color.R, color.G, color.B);
            Color outColor = Color.FromArgb(alpha, outlineColor.R, outlineColor.G, outlineColor.B);

            // Matrix Rotation Transform around center
            Matrix oldMatrix = g.Transform;
            Matrix rotMatrix = g.Transform;
            rotMatrix.RotateAt(rotationDegrees, center);
            g.Transform = rotMatrix;

            int cx = center.X;
            int cy = center.Y;

            using (Brush mainBrush = new SolidBrush(mainColor))
            using (Brush outBrush = new SolidBrush(outColor))
            using (Pen mainPen = new Pen(mainColor, thickness))
            using (Pen outlinePen = new Pen(outColor, thickness + 2))
            {
                mainPen.StartCap = LineCap.Flat;
                mainPen.EndCap = LineCap.Flat;
                outlinePen.StartCap = LineCap.Flat;
                outlinePen.EndCap = LineCap.Flat;

                switch (type)
                {
                    case CrosshairType.Dot:
                        int dotSize = Math.Max(thickness * 2, 4) + (size / 4);
                        if (showOutline) FillDot(g, outBrush, cx, cy, dotSize + 2, centerOnGridLine);
                        FillDot(g, mainBrush, cx, cy, dotSize, centerOnGridLine);
                        break;

                    case CrosshairType.GlowDot:
                        int gSize = Math.Max(size, 8);
                        for (int i = 3; i >= 1; i--)
                        {
                            int gAlpha = Math.Max(10, alpha / (i * 2));
                            using (Brush glow = new SolidBrush(Color.FromArgb(gAlpha, color.R, color.G, color.B)))
                            {
                                int radius = gSize + (i * 4);
                                FillDot(g, glow, cx, cy, radius, centerOnGridLine);
                            }
                        }
                        FillDot(g, mainBrush, cx, cy, gSize / 2, centerOnGridLine);
                        break;

                    case CrosshairType.HollowCircle:
                        int hRad = size + gap;
                        if (showOutline) g.DrawEllipse(outlinePen, cx - hRad, cy - hRad, hRad * 2, hRad * 2);
                        g.DrawEllipse(mainPen, cx - hRad, cy - hRad, hRad * 2, hRad * 2);
                        break;

                    case CrosshairType.CircleDot:
                        int cdRad = size + gap;
                        if (showOutline) g.DrawEllipse(outlinePen, cx - cdRad, cy - cdRad, cdRad * 2, cdRad * 2);
                        g.DrawEllipse(mainPen, cx - cdRad, cy - cdRad, cdRad * 2, cdRad * 2);

                        int cdDot = Math.Max(thickness + 2, 4);
                        if (showOutline) FillDot(g, outBrush, cx, cy, cdDot + 2, centerOnGridLine);
                        FillDot(g, mainBrush, cx, cy, cdDot, centerOnGridLine);
                        break;

                    case CrosshairType.DoubleCircle:
                        int r1 = size + gap;
                        int r2 = size + gap + 8;
                        if (showOutline)
                        {
                            g.DrawEllipse(outlinePen, cx - r1, cy - r1, r1 * 2, r1 * 2);
                            g.DrawEllipse(outlinePen, cx - r2, cy - r2, r2 * 2, r2 * 2);
                        }
                        g.DrawEllipse(mainPen, cx - r1, cy - r1, r1 * 2, r1 * 2);
                        g.DrawEllipse(mainPen, cx - r2, cy - r2, r2 * 2, r2 * 2);
                        break;

                    case CrosshairType.ClassicCross:
                    case CrosshairType.CrossDot:
                    case CrosshairType.GapCross:
                        int effGap = (type == CrosshairType.GapCross) ? gap + 6 : gap;
                        Point t1 = new Point(cx, cy - effGap - size);
                        Point t2 = new Point(cx, cy - effGap);
                        Point b1 = new Point(cx, cy + effGap);
                        Point b2 = new Point(cx, cy + effGap + size);
                        Point l1 = new Point(cx - effGap - size, cy);
                        Point l2 = new Point(cx - effGap, cy);
                        Point r11 = new Point(cx + effGap, cy);
                        Point r22 = new Point(cx + effGap + size, cy);

                        if (showOutline)
                        {
                            g.DrawLine(outlinePen, t1, t2); g.DrawLine(outlinePen, b1, b2);
                            g.DrawLine(outlinePen, l1, l2); g.DrawLine(outlinePen, r11, r22);
                        }
                        g.DrawLine(mainPen, t1, t2); g.DrawLine(mainPen, b1, b2);
                        g.DrawLine(mainPen, l1, l2); g.DrawLine(mainPen, r11, r22);

                        if (type == CrosshairType.CrossDot)
                        {
                            int cDot = Math.Max(thickness + 2, 4);
                            if (showOutline) FillDot(g, outBrush, cx, cy, cDot + 2, centerOnGridLine);
                            FillDot(g, mainBrush, cx, cy, cDot, centerOnGridLine);
                        }
                        break;

                    case CrosshairType.TShape:
                        Point tb1 = new Point(cx, cy + gap);
                        Point tb2 = new Point(cx, cy + gap + size);
                        Point tl1 = new Point(cx - gap - size, cy);
                        Point tl2 = new Point(cx - gap, cy);
                        Point tr1 = new Point(cx + gap, cy);
                        Point tr2 = new Point(cx + gap + size, cy);

                        if (showOutline)
                        {
                            g.DrawLine(outlinePen, tb1, tb2);
                            g.DrawLine(outlinePen, tl1, tl2);
                            g.DrawLine(outlinePen, tr1, tr2);
                        }
                        g.DrawLine(mainPen, tb1, tb2);
                        g.DrawLine(mainPen, tl1, tl2);
                        g.DrawLine(mainPen, tr1, tr2);
                        break;

                    case CrosshairType.ChevronUp:
                        Point[] chv = new Point[] {
                            new Point(cx - size, cy + gap + size),
                            new Point(cx, cy + gap),
                            new Point(cx + size, cy + gap + size)
                        };
                        if (showOutline) g.DrawLines(outlinePen, chv);
                        g.DrawLines(mainPen, chv);
                        break;

                    case CrosshairType.ChevronDouble:
                        Point[] chv1 = new Point[] {
                            new Point(cx - size, cy + gap + size),
                            new Point(cx, cy + gap),
                            new Point(cx + size, cy + gap + size)
                        };
                        Point[] chv2 = new Point[] {
                            new Point(cx - size, cy + gap + size + 6),
                            new Point(cx, cy + gap + 6),
                            new Point(cx + size, cy + gap + size + 6)
                        };
                        if (showOutline) { g.DrawLines(outlinePen, chv1); g.DrawLines(outlinePen, chv2); }
                        g.DrawLines(mainPen, chv1); g.DrawLines(mainPen, chv2);
                        break;

                    case CrosshairType.ChevronDown:
                        Point[] chvd = new Point[] {
                            new Point(cx - size, cy - gap - size),
                            new Point(cx, cy - gap),
                            new Point(cx + size, cy - gap - size)
                        };
                        if (showOutline) g.DrawLines(outlinePen, chvd);
                        g.DrawLines(mainPen, chvd);
                        break;

                    case CrosshairType.Triangle:
                        Point[] tri = new Point[] {
                            new Point(cx, cy - gap - size),
                            new Point(cx + size, cy + gap + size),
                            new Point(cx - size, cy + gap + size)
                        };
                        if (showOutline) g.DrawPolygon(outlinePen, tri);
                        g.DrawPolygon(mainPen, tri);
                        break;

                    case CrosshairType.Diamond:
                    case CrosshairType.DiamondDot:
                        int dSz = size + gap;
                        Point[] dPts = new Point[] {
                            new Point(cx, cy - dSz),
                            new Point(cx + dSz, cy),
                            new Point(cx, cy + dSz),
                            new Point(cx - dSz, cy)
                        };
                        if (showOutline) g.DrawPolygon(outlinePen, dPts);
                        g.DrawPolygon(mainPen, dPts);

                        if (type == CrosshairType.DiamondDot)
                        {
                            int dDot = Math.Max(thickness + 1, 3);
                            if (showOutline) FillDot(g, outBrush, cx, cy, dDot + 2, centerOnGridLine);
                            FillDot(g, mainBrush, cx, cy, dDot, centerOnGridLine);
                        }
                        break;

                    case CrosshairType.VectorX:
                    case CrosshairType.VectorXDot:
                        int off = (int)(size * 0.7f) + gap;
                        Point x1a = new Point(cx - off, cy - off); Point x1b = new Point(cx - gap, cy - gap);
                        Point x2a = new Point(cx + gap, cy + gap); Point x2b = new Point(cx + off, cy + off);
                        Point x3a = new Point(cx + off, cy - off); Point x3b = new Point(cx + gap, cy - gap);
                        Point x4a = new Point(cx - gap, cy + gap); Point x4b = new Point(cx - off, cy + off);

                        if (showOutline)
                        {
                            g.DrawLine(outlinePen, x1a, x1b); g.DrawLine(outlinePen, x2a, x2b);
                            g.DrawLine(outlinePen, x3a, x3b); g.DrawLine(outlinePen, x4a, x4b);
                        }
                        g.DrawLine(mainPen, x1a, x1b); g.DrawLine(mainPen, x2a, x2b);
                        g.DrawLine(mainPen, x3a, x3b); g.DrawLine(mainPen, x4a, x4b);

                        if (type == CrosshairType.VectorXDot)
                        {
                            int vxDot = Math.Max(thickness + 1, 3);
                            if (showOutline) FillDot(g, outBrush, cx, cy, vxDot + 2, centerOnGridLine);
                            FillDot(g, mainBrush, cx, cy, vxDot, centerOnGridLine);
                        }
                        break;

                    case CrosshairType.Star4:
                        int stSz = size + gap;
                        Point[] star = new Point[] {
                            new Point(cx, cy - stSz), new Point(cx + gap, cy - gap),
                            new Point(cx + stSz, cy), new Point(cx + gap, cy + gap),
                            new Point(cx, cy + stSz), new Point(cx - gap, cy + gap),
                            new Point(cx - stSz, cy), new Point(cx - gap, cy - gap)
                        };
                        if (showOutline) g.DrawPolygon(outlinePen, star);
                        g.DrawPolygon(mainPen, star);
                        break;

                    case CrosshairType.Box:
                    case CrosshairType.BoxDot:
                        int bSz = size + gap;
                        Rectangle boxRect = new Rectangle(cx - bSz, cy - bSz, bSz * 2, bSz * 2);
                        if (showOutline) g.DrawRectangle(outlinePen, boxRect);
                        g.DrawRectangle(mainPen, boxRect);

                        if (type == CrosshairType.BoxDot)
                        {
                            int bxDot = Math.Max(thickness + 1, 3);
                            if (showOutline) FillDot(g, outBrush, cx, cy, bxDot + 2, centerOnGridLine);
                            FillDot(g, mainBrush, cx, cy, bxDot, centerOnGridLine);
                        }
                        break;

                    case CrosshairType.TargetLock:
                        int tSz = size + gap;
                        int arm = Math.Max(size / 2, 4);

                        // Top-Left bracket
                        Point[] tl = new Point[] { new Point(cx - tSz, cy - tSz + arm), new Point(cx - tSz, cy - tSz), new Point(cx - tSz + arm, cy - tSz) };
                        // Top-Right bracket
                        Point[] tr = new Point[] { new Point(cx + tSz - arm, cy - tSz), new Point(cx + tSz, cy - tSz), new Point(cx + tSz, cy - tSz + arm) };
                        // Bottom-Left bracket
                        Point[] bl = new Point[] { new Point(cx - tSz, cy + tSz - arm), new Point(cx - tSz, cy + tSz), new Point(cx - tSz + arm, cy + tSz) };
                        // Bottom-Right bracket
                        Point[] br = new Point[] { new Point(cx + tSz - arm, cy + tSz), new Point(cx + tSz, cy + tSz), new Point(cx + tSz, cy + tSz - arm) };

                        if (showOutline)
                        {
                            g.DrawLines(outlinePen, tl); g.DrawLines(outlinePen, tr);
                            g.DrawLines(outlinePen, bl); g.DrawLines(outlinePen, br);
                        }
                        g.DrawLines(mainPen, tl); g.DrawLines(mainPen, tr);
                        g.DrawLines(mainPen, bl); g.DrawLines(mainPen, br);

                        // Center dot
                        int targetDot = Math.Max(thickness + 1, 3);
                        if (showOutline) FillDot(g, outBrush, cx, cy, targetDot + 2, centerOnGridLine);
                        FillDot(g, mainBrush, cx, cy, targetDot, centerOnGridLine);
                        break;

                    case CrosshairType.Biohazard:
                        int bRad = size + gap;
                        for (int angle = 0; angle < 360; angle += 120)
                        {
                            double rad = angle * Math.PI / 180.0;
                            int bx = cx + (int)(bRad * Math.Cos(rad));
                            int by = cy + (int)(bRad * Math.Sin(rad));

                            if (showOutline) g.DrawEllipse(outlinePen, bx - bRad / 2, by - bRad / 2, bRad, bRad);
                            g.DrawEllipse(mainPen, bx - bRad / 2, by - bRad / 2, bRad, bRad);
                        }
                        int bCenterDot = Math.Max(thickness + 2, 4);
                        FillDot(g, mainBrush, cx, cy, bCenterDot, centerOnGridLine);
                        break;

                    case CrosshairType.NeedleCross:
                        int nLen = size + gap + 10;
                        Point[] pT = new Point[] { new Point(cx - thickness, cy - gap), new Point(cx + thickness, cy - gap), new Point(cx, cy - nLen) };
                        Point[] pB = new Point[] { new Point(cx - thickness, cy + gap), new Point(cx + thickness, cy + gap), new Point(cx, cy + nLen) };
                        Point[] pL = new Point[] { new Point(cx - gap, cy - thickness), new Point(cx - gap, cy + thickness), new Point(cx - nLen, cy) };
                        Point[] pR = new Point[] { new Point(cx + gap, cy - thickness), new Point(cx + gap, cy + thickness), new Point(cx + nLen, cy) };

                        if (showOutline)
                        {
                            g.FillPolygon(outBrush, pT); g.FillPolygon(outBrush, pB);
                            g.FillPolygon(outBrush, pL); g.FillPolygon(outBrush, pR);
                        }
                        g.FillPolygon(mainBrush, pT); g.FillPolygon(mainBrush, pB);
                        g.FillPolygon(mainBrush, pL); g.FillPolygon(mainBrush, pR);
                        break;

                    case CrosshairType.CircleArcs:
                        int aRad = size + gap;
                        if (showOutline)
                        {
                            g.DrawArc(outlinePen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 15, 60);
                            g.DrawArc(outlinePen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 105, 60);
                            g.DrawArc(outlinePen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 195, 60);
                            g.DrawArc(outlinePen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 285, 60);
                        }
                        g.DrawArc(mainPen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 15, 60);
                        g.DrawArc(mainPen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 105, 60);
                        g.DrawArc(mainPen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 195, 60);
                        g.DrawArc(mainPen, cx - aRad, cy - aRad, aRad * 2, aRad * 2, 285, 60);
                        break;

                    case CrosshairType.CrossArcs:
                    case CrosshairType.DotArcs:
                        int caRad = size + gap + 4;
                        if (showOutline)
                        {
                            g.DrawArc(outlinePen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 20, 50);
                            g.DrawArc(outlinePen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 110, 50);
                            g.DrawArc(outlinePen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 200, 50);
                            g.DrawArc(outlinePen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 290, 50);
                        }
                        g.DrawArc(mainPen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 20, 50);
                        g.DrawArc(mainPen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 110, 50);
                        g.DrawArc(mainPen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 200, 50);
                        g.DrawArc(mainPen, cx - caRad, cy - caRad, caRad * 2, caRad * 2, 290, 50);

                        if (type == CrosshairType.CrossArcs)
                        {
                            Point ct1 = new Point(cx, cy - gap - size); Point ct2 = new Point(cx, cy - gap);
                            Point cb1 = new Point(cx, cy + gap); Point cb2 = new Point(cx, cy + gap + size);
                            Point cl1 = new Point(cx - gap - size, cy); Point cl2 = new Point(cx - gap, cy);
                            Point cr1 = new Point(cx + gap, cy); Point cr2 = new Point(cx + gap + size, cy);
                            if (showOutline) { g.DrawLine(outlinePen, ct1, ct2); g.DrawLine(outlinePen, cb1, cb2); g.DrawLine(outlinePen, cl1, cl2); g.DrawLine(outlinePen, cr1, cr2); }
                            g.DrawLine(mainPen, ct1, ct2); g.DrawLine(mainPen, cb1, cb2); g.DrawLine(mainPen, cl1, cl2); g.DrawLine(mainPen, cr1, cr2);
                        }
                        else
                        {
                            int daDot = Math.Max(thickness + 2, 4);
                            if (showOutline) FillDot(g, outBrush, cx, cy, daDot + 2, centerOnGridLine);
                            FillDot(g, mainBrush, cx, cy, daDot, centerOnGridLine);
                        }
                        break;

                    case CrosshairType.ChevronLeftRight:
                        Point[] clft = new Point[] { new Point(cx - gap - size, cy - size), new Point(cx - gap, cy), new Point(cx - gap - size, cy + size) };
                        Point[] crgt = new Point[] { new Point(cx + gap + size, cy - size), new Point(cx + gap, cy), new Point(cx + gap + size, cy + size) };
                        if (showOutline) { g.DrawLines(outlinePen, clft); g.DrawLines(outlinePen, crgt); }
                        g.DrawLines(mainPen, clft); g.DrawLines(mainPen, crgt);
                        break;

                    case CrosshairType.DoubleDot:
                        int ddSz = Math.Max(thickness * 2, 4);
                        float ddHalf = ddSz / 2f;
                        if (showOutline)
                        {
                            FillDot(g, outBrush, cx, cy - gap - ddHalf, ddSz + 2, centerOnGridLine);
                            FillDot(g, outBrush, cx, cy + gap + ddHalf, ddSz + 2, centerOnGridLine);
                        }
                        FillDot(g, mainBrush, cx, cy - gap - ddHalf, ddSz, centerOnGridLine);
                        FillDot(g, mainBrush, cx, cy + gap + ddHalf, ddSz, centerOnGridLine);
                        break;

                    case CrosshairType.TripleDot:
                        int tdSz = Math.Max(thickness * 2, 4);
                        Point p1 = new Point(cx, cy - gap - size);
                        Point p2 = new Point(cx - size, cy + gap);
                        Point p3 = new Point(cx + size, cy + gap);
                        if (showOutline)
                        {
                            FillDot(g, outBrush, p1.X, p1.Y, tdSz + 2, centerOnGridLine);
                            FillDot(g, outBrush, p2.X, p2.Y, tdSz + 2, centerOnGridLine);
                            FillDot(g, outBrush, p3.X, p3.Y, tdSz + 2, centerOnGridLine);
                        }
                        FillDot(g, mainBrush, p1.X, p1.Y, tdSz, centerOnGridLine);
                        FillDot(g, mainBrush, p2.X, p2.Y, tdSz, centerOnGridLine);
                        FillDot(g, mainBrush, p3.X, p3.Y, tdSz, centerOnGridLine);
                        break;

                    case CrosshairType.HeavyCross:
                        int hSize = size + gap + 4;
                        int hThick = Math.Max(thickness + 3, 5);
                        using (Pen hPen = new Pen(mainColor, hThick))
                        using (Pen hOutPen = new Pen(outColor, hThick + 2))
                        {
                            if (showOutline)
                            {
                                g.DrawLine(hOutPen, cx, cy - hSize, cx, cy + hSize);
                                g.DrawLine(hOutPen, cx - hSize, cy, cx + hSize, cy);
                            }
                            g.DrawLine(hPen, cx, cy - hSize, cx, cy + hSize);
                            g.DrawLine(hPen, cx - hSize, cy, cx + hSize, cy);
                        }
                        break;

                    case CrosshairType.RadarCross:
                        int rdRad = size + gap + 10;
                        if (showOutline) g.DrawEllipse(outlinePen, cx - rdRad, cy - rdRad, rdRad * 2, rdRad * 2);
                        g.DrawEllipse(mainPen, cx - rdRad, cy - rdRad, rdRad * 2, rdRad * 2);

                        // Hash marks
                        g.DrawLine(mainPen, cx, cy - rdRad - 4, cx, cy - rdRad + 4);
                        g.DrawLine(mainPen, cx, cy + rdRad - 4, cx, cy + rdRad + 4);
                        g.DrawLine(mainPen, cx - rdRad - 4, cy, cx - rdRad + 4, cy);
                        g.DrawLine(mainPen, cx + rdRad - 4, cy, cx + rdRad + 4, cy);

                        // Center dot
                        FillDot(g, mainBrush, cx, cy, 6, centerOnGridLine);
                        break;
                }
            }

            g.Transform = oldMatrix;
        }
    }
}
