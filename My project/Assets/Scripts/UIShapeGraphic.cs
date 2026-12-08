using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thành phần vẽ Vector UI sắc nét theo phong cách Arcade cổ điển (kiểu Flappy Bird):
/// Hỗ trợ bảng bo góc viền đậm sắc nét, nút bấm nổi 3D, huy chương tròn, đồng xu, trái tim, ngôi sao, khiên, vương miện.
/// Không cần phụ thuộc vào file ảnh sprite bên ngoài.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class UIShapeGraphic : MaskableGraphic
{
    public enum ShapeType
    {
        RoundedRect,
        Circle,
        Ring,
        CoinIcon,
        HeartIcon,
        ShieldIcon,
        StarIcon,
        CrownIcon,
        FlameIcon,
        SpikeIcon,
        SnowIcon,
        PlayTriangleIcon,
        MapFoldIcon,
        ShopBagIcon,
        TrophyIcon,
        GearIcon
    }

    public ShapeType shapeType = ShapeType.RoundedRect;
    [Min(0f)] public float cornerRadius = 10f;
    [Min(0f)] public float borderThickness = 3f;
    public Color borderColor = new Color(0.33f, 0.22f, 0.28f, 1f); // Viền nâu sẫm kiểu Flappy Bird (#543847)

    public bool useGradient = false;
    public Color bottomColor = new Color(0.82f, 0.78f, 0.52f, 1f);

    [Range(3, 20)] public int cornerSegments = 6;

    private readonly List<Vector2> outerPoints = new List<Vector2>(96);
    private readonly List<Vector2> innerPoints = new List<Vector2>(96);

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        if (r.width <= 0.5f || r.height <= 0.5f) return;

        switch (shapeType)
        {
            case ShapeType.RoundedRect:
                DrawRoundedRect(vh, r);
                break;
            case ShapeType.Circle:
                DrawEllipse(vh, r, false);
                break;
            case ShapeType.Ring:
                DrawEllipse(vh, r, true);
                break;
            case ShapeType.CoinIcon:
                DrawCoinIcon(vh, r);
                break;
            case ShapeType.HeartIcon:
                DrawHeartIcon(vh, r);
                break;
            case ShapeType.ShieldIcon:
                DrawShieldIcon(vh, r);
                break;
            case ShapeType.StarIcon:
                DrawStarIcon(vh, r);
                break;
            case ShapeType.CrownIcon:
                DrawCrownIcon(vh, r);
                break;
            case ShapeType.FlameIcon:
                DrawFlameIcon(vh, r);
                break;
            case ShapeType.SpikeIcon:
                DrawSpikeIcon(vh, r);
                break;
            case ShapeType.SnowIcon:
                DrawSnowIcon(vh, r);
                break;
            case ShapeType.PlayTriangleIcon:
                DrawPlayTriangleIcon(vh, r);
                break;
            case ShapeType.MapFoldIcon:
                DrawMapFoldIcon(vh, r);
                break;
            case ShapeType.ShopBagIcon:
                DrawShopBagIcon(vh, r);
                break;
            case ShapeType.TrophyIcon:
                DrawTrophyIcon(vh, r);
                break;
            case ShapeType.GearIcon:
                DrawGearIcon(vh, r);
                break;
        }
    }

    private Color EvalColor(Vector2 pos, Rect rect)
    {
        if (!useGradient || rect.height <= 0.001f) return color;
        float t = Mathf.Clamp01((pos.y - rect.yMin) / rect.height);
        return Color.Lerp(bottomColor, color, t);
    }

    private void DrawRoundedRect(VertexHelper vh, Rect rect)
    {
        float hx = rect.width * 0.5f;
        float hy = rect.height * 0.5f;
        Vector2 center = rect.center;
        float maxR = Mathf.Min(hx, hy);
        float r = Mathf.Clamp(cornerRadius, 0f, maxR);
        int segs = Mathf.Clamp(cornerSegments, 2, 20);

        BuildRoundedRectPoints(outerPoints, center, hx, hy, r, segs);

        float bt = Mathf.Clamp(borderThickness, 0f, maxR);
        if (bt > 0.05f && hx - bt > 0.2f && hy - bt > 0.2f)
        {
            BuildRoundedRectPoints(innerPoints, center, hx - bt, hy - bt, Mathf.Max(0f, r - bt), segs);
            AddFan(vh, center, innerPoints, rect, true, color);
            AddRingStrip(vh, innerPoints, outerPoints, borderColor);
        }
        else
        {
            AddFan(vh, center, outerPoints, rect, true, color);
        }
    }

    private void BuildRoundedRectPoints(List<Vector2> pts, Vector2 center, float hx, float hy, float r, int segs)
    {
        pts.Clear();
        Vector2[] cc =
        {
            new Vector2(center.x + hx - r, center.y + hy - r),
            new Vector2(center.x - hx + r, center.y + hy - r),
            new Vector2(center.x - hx + r, center.y - hy + r),
            new Vector2(center.x + hx - r, center.y - hy + r)
        };

        for (int c = 0; c < 4; c++)
        {
            float start = c * Mathf.PI * 0.5f;
            for (int i = 0; i <= segs; i++)
            {
                float a = start + (i / (float)segs) * (Mathf.PI * 0.5f);
                pts.Add(new Vector2(cc[c].x + Mathf.Cos(a) * r, cc[c].y + Mathf.Sin(a) * r));
            }
        }
    }

    private void DrawEllipse(VertexHelper vh, Rect rect, bool ringOnly)
    {
        float rx = rect.width * 0.5f;
        float ry = rect.height * 0.5f;
        Vector2 center = rect.center;
        int totalSegs = Mathf.Clamp(cornerSegments * 6, 24, 72);

        BuildEllipsePoints(outerPoints, center, rx, ry, totalSegs);
        float maxT = Mathf.Min(rx, ry);
        float bt = ringOnly
            ? Mathf.Clamp(borderThickness > 0.05f ? borderThickness : maxT * 0.16f, 0.5f, maxT)
            : Mathf.Clamp(borderThickness, 0f, maxT);

        if (ringOnly)
        {
            if (rx - bt <= 0.2f || ry - bt <= 0.2f)
            {
                AddFan(vh, center, outerPoints, rect, true, color);
            }
            else
            {
                BuildEllipsePoints(innerPoints, center, rx - bt, ry - bt, totalSegs);
                AddRingStrip(vh, innerPoints, outerPoints, color);
            }
        }
        else if (bt > 0.05f && rx - bt > 0.2f && ry - bt > 0.2f)
        {
            BuildEllipsePoints(innerPoints, center, rx - bt, ry - bt, totalSegs);
            AddFan(vh, center, innerPoints, rect, true, color);
            AddRingStrip(vh, innerPoints, outerPoints, borderColor);
        }
        else
        {
            AddFan(vh, center, outerPoints, rect, true, color);
        }
    }

    private void BuildEllipsePoints(List<Vector2> pts, Vector2 center, float rx, float ry, int segs)
    {
        pts.Clear();
        for (int i = 0; i < segs; i++)
        {
            float a = (i / (float)segs) * Mathf.PI * 2f;
            pts.Add(new Vector2(center.x + Mathf.Cos(a) * rx, center.y + Mathf.Sin(a) * ry));
        }
    }

    private void DrawCoinIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float r = Mathf.Min(rect.width, rect.height) * 0.48f;
        Color outline = new Color(0.32f, 0.20f, 0.08f, color.a);
        Color goldMain = color;
        Color goldInner = Color.Lerp(color, new Color(1f, 0.94f, 0.55f, color.a), 0.45f);
        Color slotCol = new Color(0.70f, 0.44f, 0.08f, color.a);

        BuildEllipsePoints(outerPoints, c, r, r, 28);
        AddFan(vh, c, outerPoints, rect, false, outline);

        BuildEllipsePoints(outerPoints, c, r * 0.84f, r * 0.84f, 28);
        AddFan(vh, c, outerPoints, rect, false, goldMain);

        BuildEllipsePoints(outerPoints, c, r * 0.62f, r * 0.62f, 24);
        AddFan(vh, c, outerPoints, rect, false, goldInner);

        // Khe dọc dập nổi ở tâm đồng xu cổ điển
        AddQuad(vh,
            new Vector2(c.x - r * 0.13f, c.y - r * 0.34f),
            new Vector2(c.x - r * 0.13f, c.y + r * 0.34f),
            new Vector2(c.x + r * 0.13f, c.y + r * 0.34f),
            new Vector2(c.x + r * 0.13f, c.y - r * 0.34f),
            slotCol);
    }

    private void DrawHeartIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float offsetY = rect.height * 0.05f;

        if (borderThickness > 0.1f)
        {
            BuildHeartPoints(outerPoints, c, offsetY, (rect.width * 0.48f) / 16f, (rect.height * 0.48f) / 16f);
            AddFan(vh, new Vector2(c.x, c.y + offsetY), outerPoints, rect, false, borderColor);
        }

        BuildHeartPoints(innerPoints, c, offsetY, (rect.width * 0.40f) / 16f, (rect.height * 0.40f) / 16f);
        AddFan(vh, new Vector2(c.x, c.y + offsetY), innerPoints, rect, true, color);
    }

    private void BuildHeartPoints(List<Vector2> pts, Vector2 c, float offsetY, float sx, float sy)
    {
        pts.Clear();
        int samples = 38;
        for (int i = 0; i < samples; i++)
        {
            float t = (i / (float)samples) * Mathf.PI * 2f;
            float sinT = Mathf.Sin(t);
            float x = 16f * sinT * sinT * sinT;
            float y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t);
            pts.Add(new Vector2(c.x + x * sx, c.y + offsetY + y * sy));
        }
    }

    private void DrawShieldIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.46f;
        float hy = rect.height * 0.48f;

        BuildShieldPoints(outerPoints, c, hx, hy);
        AddFan(vh, c, outerPoints, rect, false, borderColor);

        BuildShieldPoints(innerPoints, c, hx * 0.80f, hy * 0.82f);
        AddFan(vh, c, innerPoints, rect, true, color);

        BuildShieldPoints(outerPoints, c, hx * 0.48f, hy * 0.50f);
        Color hi = Color.Lerp(color, Color.white, 0.42f);
        AddFan(vh, c, outerPoints, rect, false, hi);
    }

    private void BuildShieldPoints(List<Vector2> pts, Vector2 c, float hx, float hy)
    {
        pts.Clear();
        pts.Add(new Vector2(c.x,              c.y + hy * 0.95f));
        pts.Add(new Vector2(c.x - hx * 0.86f, c.y + hy * 0.68f));
        pts.Add(new Vector2(c.x - hx * 0.80f, c.y + hy * 0.05f));
        pts.Add(new Vector2(c.x - hx * 0.48f, c.y - hy * 0.52f));
        pts.Add(new Vector2(c.x,              c.y - hy * 0.96f));
        pts.Add(new Vector2(c.x + hx * 0.48f, c.y - hy * 0.52f));
        pts.Add(new Vector2(c.x + hx * 0.80f, c.y + hy * 0.05f));
        pts.Add(new Vector2(c.x + hx * 0.86f, c.y + hy * 0.68f));
    }

    private void DrawStarIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float outerR = Mathf.Min(rect.width, rect.height) * 0.48f;
        if (borderThickness > 0.1f)
        {
            BuildStarPoints(outerPoints, c, outerR, outerR * 0.46f);
            AddFan(vh, c, outerPoints, rect, false, borderColor);
            outerR *= 0.82f;
        }
        BuildStarPoints(innerPoints, c, outerR, outerR * 0.45f);
        AddFan(vh, c, innerPoints, rect, true, color);
    }

    private void BuildStarPoints(List<Vector2> pts, Vector2 c, float outerR, float innerR)
    {
        pts.Clear();
        for (int i = 0; i < 10; i++)
        {
            float a = (Mathf.PI * 0.5f) + (i / 10f) * Mathf.PI * 2f;
            float r = (i % 2 == 0) ? outerR : innerR;
            pts.Add(new Vector2(c.x + Mathf.Cos(a) * r, c.y + Mathf.Sin(a) * r));
        }
    }

    private void DrawCrownIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.44f;
        float hy = rect.height * 0.40f;

        outerPoints.Clear();
        outerPoints.Add(new Vector2(c.x - hx * 0.82f, c.y - hy * 0.78f));
        outerPoints.Add(new Vector2(c.x - hx * 0.96f, c.y + hy * 0.65f));
        outerPoints.Add(new Vector2(c.x - hx * 0.42f, c.y + hy * 0.02f));
        outerPoints.Add(new Vector2(c.x,              c.y + hy * 0.88f));
        outerPoints.Add(new Vector2(c.x + hx * 0.42f, c.y + hy * 0.02f));
        outerPoints.Add(new Vector2(c.x + hx * 0.96f, c.y + hy * 0.65f));
        outerPoints.Add(new Vector2(c.x + hx * 0.82f, c.y - hy * 0.78f));
        AddFan(vh, new Vector2(c.x, c.y - hy * 0.25f), outerPoints, rect, true, color);
    }

    private void DrawFlameIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.42f;
        float hy = rect.height * 0.46f;

        outerPoints.Clear();
        outerPoints.Add(new Vector2(c.x,              c.y + hy * 0.96f));
        outerPoints.Add(new Vector2(c.x - hx * 0.65f, c.y + hy * 0.25f));
        outerPoints.Add(new Vector2(c.x - hx * 0.85f, c.y - hy * 0.35f));
        outerPoints.Add(new Vector2(c.x - hx * 0.42f, c.y - hy * 0.90f));
        outerPoints.Add(new Vector2(c.x + hx * 0.42f, c.y - hy * 0.90f));
        outerPoints.Add(new Vector2(c.x + hx * 0.85f, c.y - hy * 0.35f));
        outerPoints.Add(new Vector2(c.x + hx * 0.58f, c.y + hy * 0.30f));
        AddFan(vh, c, outerPoints, rect, true, color);
    }

    private void DrawSpikeIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.45f;
        float hy = rect.height * 0.45f;

        for (int i = -1; i <= 1; i++)
        {
            float cx = c.x + i * hx * 0.58f;
            float topY = (i == 0) ? c.y + hy * 0.88f : c.y + hy * 0.55f;
            AddTrianglePts(vh,
                new Vector2(cx - hx * 0.34f, c.y - hy * 0.75f),
                new Vector2(cx, topY),
                new Vector2(cx + hx * 0.34f, c.y - hy * 0.75f),
                color);
        }
    }

    private void DrawSnowIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float r = Mathf.Min(rect.width, rect.height) * 0.44f;
        float t = r * 0.15f;

        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.PI / 3f;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            Vector2 perp = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)) * t;
            AddQuad(vh, c - dir - perp, c - dir + perp, c + dir + perp, c + dir - perp, color);
        }
    }

    private void DrawPlayTriangleIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.44f;
        float hy = rect.height * 0.44f;

        // Tam giác Play cân đối hơi dịch nhẹ sang phải để cân tâm thị giác
        AddTrianglePts(vh,
            new Vector2(c.x - hx * 0.56f, c.y + hy * 0.84f),
            new Vector2(c.x + hx * 0.84f, c.y),
            new Vector2(c.x - hx * 0.56f, c.y - hy * 0.84f),
            color);
    }

    private void DrawMapFoldIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.46f;
        float hy = rect.height * 0.42f;
        float slant = hy * 0.22f;

        Color bright = color;
        Color midShade = new Color(color.r * 0.80f, color.g * 0.80f, color.b * 0.82f, color.a);

        // Tấm bản đồ gấp 3 nếp (Trái - Giữa đổ bóng - Phải)
        AddQuad(vh,
            new Vector2(c.x - hx * 0.92f, c.y - hy * 0.82f - slant * 0.5f),
            new Vector2(c.x - hx * 0.92f, c.y + hy * 0.82f - slant * 0.5f),
            new Vector2(c.x - hx * 0.33f, c.y + hy * 0.82f + slant * 0.5f),
            new Vector2(c.x - hx * 0.33f, c.y - hy * 0.82f + slant * 0.5f),
            bright);

        AddQuad(vh,
            new Vector2(c.x - hx * 0.27f, c.y - hy * 0.82f + slant * 0.5f),
            new Vector2(c.x - hx * 0.27f, c.y + hy * 0.82f + slant * 0.5f),
            new Vector2(c.x + hx * 0.27f, c.y + hy * 0.82f - slant * 0.5f),
            new Vector2(c.x + hx * 0.27f, c.y - hy * 0.82f - slant * 0.5f),
            midShade);

        AddQuad(vh,
            new Vector2(c.x + hx * 0.33f, c.y - hy * 0.82f - slant * 0.5f),
            new Vector2(c.x + hx * 0.33f, c.y + hy * 0.82f - slant * 0.5f),
            new Vector2(c.x + hx * 0.92f, c.y + hy * 0.82f + slant * 0.5f),
            new Vector2(c.x + hx * 0.92f, c.y - hy * 0.82f + slant * 0.5f),
            bright);
    }

    private void DrawShopBagIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.45f;
        float hy = rect.height * 0.46f;

        // Thân túi mua hàng (hình thang vững chãi)
        AddQuad(vh,
            new Vector2(c.x - hx * 0.82f, c.y - hy * 0.88f),
            new Vector2(c.x - hx * 0.68f, c.y + hy * 0.24f),
            new Vector2(c.x + hx * 0.68f, c.y + hy * 0.24f),
            new Vector2(c.x + hx * 0.82f, c.y - hy * 0.88f),
            color);

        // Quai xách vòng cung phía trên
        int segs = 10;
        float handleY = c.y + hy * 0.24f;
        float rOuter = hx * 0.42f;
        float rInner = hx * 0.24f;
        for (int i = 0; i < segs; i++)
        {
            float a0 = (i / (float)segs) * Mathf.PI;
            float a1 = ((i + 1) / (float)segs) * Mathf.PI;

            Vector2 i0 = new Vector2(c.x + Mathf.Cos(a0) * rInner, handleY + Mathf.Sin(a0) * (hy * 0.62f * (rInner / rOuter)));
            Vector2 o0 = new Vector2(c.x + Mathf.Cos(a0) * rOuter, handleY + Mathf.Sin(a0) * (hy * 0.62f));
            Vector2 o1 = new Vector2(c.x + Mathf.Cos(a1) * rOuter, handleY + Mathf.Sin(a1) * (hy * 0.62f));
            Vector2 i1 = new Vector2(c.x + Mathf.Cos(a1) * rInner, handleY + Mathf.Sin(a1) * (hy * 0.62f * (rInner / rOuter)));
            AddQuad(vh, i0, o0, o1, i1, color);
        }

        // Huy hiệu nhỏ trang trí giữa túi
        Color badgeCol = new Color(color.r * 0.55f, color.g * 0.35f, color.b * 0.20f, color.a * 0.55f);
        BuildEllipsePoints(outerPoints, new Vector2(c.x, c.y - hy * 0.30f), hx * 0.24f, hy * 0.24f, 16);
        AddFan(vh, new Vector2(c.x, c.y - hy * 0.30f), outerPoints, rect, false, badgeCol);
    }

    private void DrawTrophyIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.46f;
        float hy = rect.height * 0.46f;

        // Bầu cúp trên & đáy bầu cúp
        AddQuad(vh,
            new Vector2(c.x - hx * 0.42f, c.y + hy * 0.04f),
            new Vector2(c.x - hx * 0.62f, c.y + hy * 0.86f),
            new Vector2(c.x + hx * 0.62f, c.y + hy * 0.86f),
            new Vector2(c.x + hx * 0.42f, c.y + hy * 0.04f),
            color);

        AddQuad(vh,
            new Vector2(c.x - hx * 0.16f, c.y - hy * 0.22f),
            new Vector2(c.x - hx * 0.42f, c.y + hy * 0.04f),
            new Vector2(c.x + hx * 0.42f, c.y + hy * 0.04f),
            new Vector2(c.x + hx * 0.16f, c.y - hy * 0.22f),
            color);

        // Hai quai cúp trái & phải
        float thick = hx * 0.14f;
        // Quai trái
        AddQuad(vh, new Vector2(c.x - hx * 0.88f, c.y + hy * 0.62f), new Vector2(c.x - hx * 0.88f, c.y + hy * 0.76f),
                    new Vector2(c.x - hx * 0.54f, c.y + hy * 0.76f), new Vector2(c.x - hx * 0.54f, c.y + hy * 0.62f), color);
        AddQuad(vh, new Vector2(c.x - hx * 0.88f, c.y + hy * 0.22f), new Vector2(c.x - hx * 0.88f, c.y + hy * 0.76f),
                    new Vector2(c.x - hx * 0.88f + thick, c.y + hy * 0.76f), new Vector2(c.x - hx * 0.88f + thick, c.y + hy * 0.22f), color);
        AddQuad(vh, new Vector2(c.x - hx * 0.88f, c.y + hy * 0.22f), new Vector2(c.x - hx * 0.44f, c.y + hy * 0.22f + thick),
                    new Vector2(c.x - hx * 0.44f, c.y + hy * 0.22f), new Vector2(c.x - hx * 0.88f, c.y + hy * 0.10f), color);

        // Quai phải
        AddQuad(vh, new Vector2(c.x + hx * 0.54f, c.y + hy * 0.62f), new Vector2(c.x + hx * 0.54f, c.y + hy * 0.76f),
                    new Vector2(c.x + hx * 0.88f, c.y + hy * 0.76f), new Vector2(c.x + hx * 0.88f, c.y + hy * 0.62f), color);
        AddQuad(vh, new Vector2(c.x + hx * 0.88f - thick, c.y + hy * 0.22f), new Vector2(c.x + hx * 0.88f - thick, c.y + hy * 0.76f),
                    new Vector2(c.x + hx * 0.88f, c.y + hy * 0.76f), new Vector2(c.x + hx * 0.88f, c.y + hy * 0.22f), color);
        AddQuad(vh, new Vector2(c.x + hx * 0.44f, c.y + hy * 0.22f), new Vector2(c.x + hx * 0.44f, c.y + hy * 0.22f + thick),
                    new Vector2(c.x + hx * 0.88f, c.y + hy * 0.22f), new Vector2(c.x + hx * 0.88f, c.y + hy * 0.10f), color);

        // Thân trụ & Đế cúp 2 bậc
        AddQuad(vh,
            new Vector2(c.x - hx * 0.14f, c.y - hy * 0.58f),
            new Vector2(c.x - hx * 0.14f, c.y - hy * 0.20f),
            new Vector2(c.x + hx * 0.14f, c.y - hy * 0.20f),
            new Vector2(c.x + hx * 0.14f, c.y - hy * 0.58f),
            color);

        AddQuad(vh,
            new Vector2(c.x - hx * 0.40f, c.y - hy * 0.73f),
            new Vector2(c.x - hx * 0.34f, c.y - hy * 0.58f),
            new Vector2(c.x + hx * 0.34f, c.y - hy * 0.58f),
            new Vector2(c.x + hx * 0.40f, c.y - hy * 0.73f),
            color);

        AddQuad(vh,
            new Vector2(c.x - hx * 0.58f, c.y - hy * 0.88f),
            new Vector2(c.x - hx * 0.54f, c.y - hy * 0.73f),
            new Vector2(c.x + hx * 0.54f, c.y - hy * 0.73f),
            new Vector2(c.x + hx * 0.58f, c.y - hy * 0.88f),
            color);
    }

    private void DrawGearIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float r = Mathf.Min(rect.width, rect.height) * 0.47f;

        // Vòng bánh răng chính có lỗ trục tròn ở tâm
        BuildEllipsePoints(innerPoints, c, r * 0.30f, r * 0.30f, 28);
        BuildEllipsePoints(outerPoints, c, r * 0.68f, r * 0.68f, 28);
        AddRingStrip(vh, innerPoints, outerPoints, color);

        // 8 Răng cưa cơ khí đều nhau quanh chu vi
        int teeth = 8;
        for (int i = 0; i < teeth; i++)
        {
            float a = (i / (float)teeth) * Mathf.PI * 2f;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            Vector2 perp = new Vector2(-dir.y, dir.x);

            Vector2 rootCenter = c + dir * (r * 0.60f);
            Vector2 tipCenter  = c + dir * (r * 0.96f);
            float halfRoot = r * 0.19f;
            float halfTip  = r * 0.13f;

            AddQuad(vh,
                rootCenter - perp * halfRoot,
                tipCenter  - perp * halfTip,
                tipCenter  + perp * halfTip,
                rootCenter + perp * halfRoot,
                color);
        }
    }

    private void AddFan(VertexHelper vh, Vector2 center, List<Vector2> pts, Rect rect, bool gradient, Color flatCol)
    {
        int n = pts.Count;
        if (n < 3) return;
        int baseIdx = vh.currentVertCount;
        AddVert(vh, center, gradient ? EvalColor(center, rect) : flatCol);
        for (int i = 0; i < n; i++)
            AddVert(vh, pts[i], gradient ? EvalColor(pts[i], rect) : flatCol);

        for (int i = 0; i < n; i++)
            vh.AddTriangle(baseIdx, baseIdx + 1 + i, baseIdx + 1 + ((i + 1) % n));
    }

    private void AddRingStrip(VertexHelper vh, List<Vector2> inner, List<Vector2> outer, Color col)
    {
        int n = Mathf.Min(inner.Count, outer.Count);
        if (n < 3) return;
        int baseIdx = vh.currentVertCount;
        for (int i = 0; i < n; i++)
        {
            AddVert(vh, inner[i], col);
            AddVert(vh, outer[i], col);
        }
        for (int i = 0; i < n; i++)
        {
            int next = (i + 1) % n;
            int i0 = baseIdx + i * 2;
            int i1 = i0 + 1;
            int n0 = baseIdx + next * 2;
            int n1 = n0 + 1;
            vh.AddTriangle(i0, i1, n1);
            vh.AddTriangle(i0, n1, n0);
        }
    }

    private static void AddQuad(VertexHelper vh, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color col)
    {
        int b = vh.currentVertCount;
        AddVert(vh, p0, col);
        AddVert(vh, p1, col);
        AddVert(vh, p2, col);
        AddVert(vh, p3, col);
        vh.AddTriangle(b, b + 1, b + 2);
        vh.AddTriangle(b, b + 2, b + 3);
    }

    private static void AddTrianglePts(VertexHelper vh, Vector2 p0, Vector2 p1, Vector2 p2, Color col)
    {
        int b = vh.currentVertCount;
        AddVert(vh, p0, col);
        AddVert(vh, p1, col);
        AddVert(vh, p2, col);
        vh.AddTriangle(b, b + 1, b + 2);
    }

    private static void AddVert(VertexHelper vh, Vector2 pos, Color col)
    {
        UIVertex v = UIVertex.simpleVert;
        v.position = new Vector3(pos.x, pos.y, 0f);
        v.color = col;
        v.uv0 = new Vector2(0.5f, 0.5f);
        vh.AddVert(v);
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
    }
#endif
}
