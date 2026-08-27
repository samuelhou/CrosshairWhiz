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
                        if (showOutline) g.FillEllipse(outBrush, cx - dotSize / 2 - 1, cy - dotSize / 2 - 1, dotSize + 2, dotSize + 2);
                        g.FillEllipse(mainBrush, cx - dotSize / 2, cy - dotSize / 2, dotSize, dotSize);
                        break;

                    case CrosshairType.GlowDot:
                        int gSize = Math.Max(size, 8);
                        for (int i = 3; i >= 1; i--)
                        {
                            int gAlpha = Math.Max(10, alpha / (i * 2));
                            using (Brush glow = new SolidBrush(Color.FromArgb(gAlpha, color.R, color.G, color.B)))
                            {
                                int radius = gSize + (i * 4);
                                g.FillEllipse(glow, cx - radius / 2, cy - radius / 2, radius, radius);
                            }
                        }
                        g.FillEllipse(mainBrush, cx - gSize / 4, cy - gSize / 4, gSize / 2, gSize / 2);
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
                        if (showOutline) g.FillEllipse(outBrush, cx - cdDot / 2 - 1, cy - cdDot / 2 - 1, cdDot + 2, cdDot + 2);
                        g.FillEllipse(mainBrush, cx - cdDot / 2, cy - cdDot / 2, cdDot, cdDot);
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
                            if (showOutline) g.FillEllipse(outBrush, cx - cDot / 2 - 1, cy - cDot / 2 - 1, cDot + 2, cDot + 2);
                            g.FillEllipse(mainBrush, cx - cDot / 2, cy - cDot / 2, cDot, cDot);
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
                            if (showOutline) g.FillEllipse(outBrush, cx - dDot / 2 - 1, cy - dDot / 2 - 1, dDot + 2, dDot + 2);
                            g.FillEllipse(mainBrush, cx - dDot / 2, cy - dDot / 2, dDot, dDot);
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
                            if (showOutline) g.FillEllipse(outBrush, cx - vxDot / 2 - 1, cy - vxDot / 2 - 1, vxDot + 2, vxDot + 2);
                            g.FillEllipse(mainBrush, cx - vxDot / 2, cy - vxDot / 2, vxDot, vxDot);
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
                            if (showOutline) g.FillEllipse(outBrush, cx - bxDot / 2 - 1, cy - bxDot / 2 - 1, bxDot + 2, bxDot + 2);
                            g.FillEllipse(mainBrush, cx - bxDot / 2, cy - bxDot / 2, bxDot, bxDot);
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
                        if (showOutline) g.FillEllipse(outBrush, cx - targetDot / 2 - 1, cy - targetDot / 2 - 1, targetDot + 2, targetDot + 2);
                        g.FillEllipse(mainBrush, cx - targetDot / 2, cy - targetDot / 2, targetDot, targetDot);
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
                        g.FillEllipse(mainBrush, cx - bCenterDot / 2, cy - bCenterDot / 2, bCenterDot, bCenterDot);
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
                            if (showOutline) g.FillEllipse(outBrush, cx - daDot / 2 - 1, cy - daDot / 2 - 1, daDot + 2, daDot + 2);
                            g.FillEllipse(mainBrush, cx - daDot / 2, cy - daDot / 2, daDot, daDot);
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
                        if (showOutline)
                        {
                            g.FillEllipse(outBrush, cx - ddSz / 2 - 1, cy - gap - ddSz - 1, ddSz + 2, ddSz + 2);
                            g.FillEllipse(outBrush, cx - ddSz / 2 - 1, cy + gap - 1, ddSz + 2, ddSz + 2);
                        }
                        g.FillEllipse(mainBrush, cx - ddSz / 2, cy - gap - ddSz, ddSz, ddSz);
                        g.FillEllipse(mainBrush, cx - ddSz / 2, cy + gap, ddSz, ddSz);
                        break;

                    case CrosshairType.TripleDot:
                        int tdSz = Math.Max(thickness * 2, 4);
                        Point p1 = new Point(cx, cy - gap - size);
                        Point p2 = new Point(cx - size, cy + gap);
                        Point p3 = new Point(cx + size, cy + gap);
                        if (showOutline)
                        {
                            g.FillEllipse(outBrush, p1.X - tdSz / 2 - 1, p1.Y - tdSz / 2 - 1, tdSz + 2, tdSz + 2);
                            g.FillEllipse(outBrush, p2.X - tdSz / 2 - 1, p2.Y - tdSz / 2 - 1, tdSz + 2, tdSz + 2);
                            g.FillEllipse(outBrush, p3.X - tdSz / 2 - 1, p3.Y - tdSz / 2 - 1, tdSz + 2, tdSz + 2);
                        }
                        g.FillEllipse(mainBrush, p1.X - tdSz / 2, p1.Y - tdSz / 2, tdSz, tdSz);
                        g.FillEllipse(mainBrush, p2.X - tdSz / 2, p2.Y - tdSz / 2, tdSz, tdSz);
                        g.FillEllipse(mainBrush, p3.X - tdSz / 2, p3.Y - tdSz / 2, tdSz, tdSz);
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
                        g.FillEllipse(mainBrush, cx - 3, cy - 3, 6, 6);
                        break;
                }
            }

            g.Transform = oldMatrix;
        }
    }
}
