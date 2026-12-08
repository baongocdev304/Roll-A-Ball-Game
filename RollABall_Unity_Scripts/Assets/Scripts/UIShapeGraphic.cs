using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thành phần đồ họa Vector UI (không cần file ảnh PNG bên ngoài):
/// Vẽ trực tiếp Khung bo góc (Rounded Card), Hình tròn, Vòng nhẫn (Ring) cho Joystick,
/// và các Icon sắc nét (Tinh thể, Trái tim, Khiên bảo vệ, Ngôi sao) ở mọi độ phân giải.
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
        GemIcon,
        HeartIcon,
        ShieldIcon,
        StarIcon
    }

    [Header("Kiểu Hình học Vector")]
    public ShapeType shapeType = ShapeType.RoundedRect;

    [Header("Bo góc & Viền (cho RoundedRect / Circle / Ring)")]
    [Min(0f)] public float cornerRadius = 16f;
    [Min(0f)] public float borderThickness = 0f;
    public Color borderColor = new Color(1f, 1f, 1f, 0.25f);

    [Header("Hiệu ứng Chuyển màu Dọc (Gradient)")]
    public bool useGradient = false;
    public Color bottomColor = new Color(0.06f, 0.09f, 0.16f, 0.9f);

    [Header("Độ mịn đường cong")]
    [Range(4, 24)] public int cornerSegments = 8;

    private readonly List<Vector2> outerPoints = new List<Vector2>(96);
    private readonly List<Vector2> innerPoints = new List<Vector2>(96);

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect r = GetPixelAdjustedRect();
        if (r.width <= 0.5f || r.height <= 0.5f)
            return;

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
            case ShapeType.GemIcon:
                DrawGemIcon(vh, r);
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
        }
    }

    private Color EvaluateFillColor(Vector2 pos, Rect rect)
    {
        if (!useGradient || rect.height <= 0.001f)
            return color;

        float t = Mathf.Clamp01((pos.y - rect.yMin) / rect.height);
        return Color.Lerp(bottomColor, color, t);
    }

    private void DrawRoundedRect(VertexHelper vh, Rect rect)
    {
        float hx = rect.width * 0.5f;
        float hy = rect.height * 0.5f;
        Vector2 center = rect.center;

        float maxR = Mathf.Min(hx, hy);
        float radius = Mathf.Clamp(cornerRadius, 0f, maxR);
        int segs = Mathf.Clamp(cornerSegments, 3, 24);

        BuildRoundedRectPoints(outerPoints, center, hx, hy, radius, segs);

        float bt = Mathf.Clamp(borderThickness, 0f, maxR);
        if (bt > 0.05f && hx - bt > 0.2f && hy - bt > 0.2f)
        {
            float innerRadius = Mathf.Max(0f, radius - bt);
            BuildRoundedRectPoints(innerPoints, center, hx - bt, hy - bt, innerRadius, segs);

            AddFanFromCenter(vh, center, innerPoints, rect, true, color);
            AddRingStrip(vh, innerPoints, outerPoints, borderColor);
        }
        else
        {
            AddFanFromCenter(vh, center, outerPoints, rect, true, color);
        }
    }

    private void BuildRoundedRectPoints(List<Vector2> pts, Vector2 center, float hx, float hy, float r, int segs)
    {
        pts.Clear();

        Vector2[] cornerCenters = new Vector2[]
        {
            new Vector2(center.x + hx - r, center.y + hy - r), // Góc trên phải (0 -> 90)
            new Vector2(center.x - hx + r, center.y + hy - r), // Góc trên trái (90 -> 180)
            new Vector2(center.x - hx + r, center.y - hy + r), // Góc dưới trái (180 -> 270)
            new Vector2(center.x + hx - r, center.y - hy + r)  // Góc dưới phải (270 -> 360)
        };

        for (int c = 0; c < 4; c++)
        {
            float startAngle = c * Mathf.PI * 0.5f;
            for (int i = 0; i <= segs; i++)
            {
                float angle = startAngle + (i / (float)segs) * (Mathf.PI * 0.5f);
                pts.Add(new Vector2(
                    cornerCenters[c].x + Mathf.Cos(angle) * r,
                    cornerCenters[c].y + Mathf.Sin(angle) * r
                ));
            }
        }
    }

    private void DrawEllipse(VertexHelper vh, Rect rect, bool ringOnly)
    {
        float rx = rect.width * 0.5f;
        float ry = rect.height * 0.5f;
        Vector2 center = rect.center;
        int totalSegs = Mathf.Clamp(cornerSegments * 6, 24, 96);

        BuildEllipsePoints(outerPoints, center, rx, ry, totalSegs);

        float maxThickness = Mathf.Min(rx, ry);
        float bt = ringOnly
            ? Mathf.Clamp(borderThickness > 0.05f ? borderThickness : maxThickness * 0.12f, 0.5f, maxThickness)
            : Mathf.Clamp(borderThickness, 0f, maxThickness);

        if (ringOnly)
        {
            if (rx - bt <= 0.2f || ry - bt <= 0.2f)
            {
                AddFanFromCenter(vh, center, outerPoints, rect, true, color);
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
            AddFanFromCenter(vh, center, innerPoints, rect, true, color);
            AddRingStrip(vh, innerPoints, outerPoints, borderColor);
        }
        else
        {
            AddFanFromCenter(vh, center, outerPoints, rect, true, color);
        }
    }

    private void BuildEllipsePoints(List<Vector2> pts, Vector2 center, float rx, float ry, int segments)
    {
        pts.Clear();
        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            pts.Add(new Vector2(
                center.x + Mathf.Cos(angle) * rx,
                center.y + Mathf.Sin(angle) * ry
            ));
        }
    }

    private void DrawGemIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.48f;
        float hy = rect.height * 0.48f;

        // Khối kim cương / tinh thể đa giác lồi
        outerPoints.Clear();
        outerPoints.Add(new Vector2(c.x + hx * 0.42f, c.y + hy * 0.88f));
        outerPoints.Add(new Vector2(c.x - hx * 0.42f, c.y + hy * 0.88f));
        outerPoints.Add(new Vector2(c.x - hx * 0.92f, c.y + hy * 0.24f));
        outerPoints.Add(new Vector2(c.x,              c.y - hy * 0.95f));
        outerPoints.Add(new Vector2(c.x + hx * 0.92f, c.y + hy * 0.24f));
        AddFanFromCenter(vh, c, outerPoints, rect, true, color);

        // Mặt cắt phản chiếu sáng phía trên tinh thể
        innerPoints.Clear();
        innerPoints.Add(new Vector2(c.x + hx * 0.30f, c.y + hy * 0.72f));
        innerPoints.Add(new Vector2(c.x - hx * 0.30f, c.y + hy * 0.72f));
        innerPoints.Add(new Vector2(c.x - hx * 0.52f, c.y + hy * 0.24f));
        innerPoints.Add(new Vector2(c.x,              c.y - hy * 0.28f));
        innerPoints.Add(new Vector2(c.x + hx * 0.52f, c.y + hy * 0.24f));
        Color highlight = Color.Lerp(color, Color.white, 0.45f);
        highlight.a = color.a * 0.65f;
        AddFanFromCenter(vh, new Vector2(c.x, c.y + hy * 0.22f), innerPoints, rect, false, highlight);
    }

    private void DrawHeartIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float scaleX = (rect.width * 0.46f) / 16f;
        float scaleY = (rect.height * 0.46f) / 16f;
        float offsetY = rect.height * 0.05f;

        outerPoints.Clear();
        int samples = 44;
        for (int i = 0; i < samples; i++)
        {
            float t = (i / (float)samples) * Mathf.PI * 2f;
            float sinT = Mathf.Sin(t);
            float x = 16f * sinT * sinT * sinT;
            float y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t);
            outerPoints.Add(new Vector2(c.x + x * scaleX, c.y + offsetY + y * scaleY));
        }

        AddFanFromCenter(vh, new Vector2(c.x, c.y + offsetY), outerPoints, rect, true, color);
    }

    private void DrawShieldIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float hx = rect.width * 0.46f;
        float hy = rect.height * 0.48f;

        BuildShieldPoints(outerPoints, c, hx, hy);
        AddFanFromCenter(vh, c, outerPoints, rect, true, color);

        BuildShieldPoints(innerPoints, c, hx * 0.64f, hy * 0.64f);
        Color coreColor = Color.Lerp(color, Color.white, 0.38f);
        coreColor.a = color.a * 0.55f;
        AddFanFromCenter(vh, c, innerPoints, rect, false, coreColor);
    }

    private void BuildShieldPoints(List<Vector2> pts, Vector2 c, float hx, float hy)
    {
        pts.Clear();
        pts.Add(new Vector2(c.x,              c.y + hy * 0.95f));
        pts.Add(new Vector2(c.x - hx * 0.85f, c.y + hy * 0.68f));
        pts.Add(new Vector2(c.x - hx * 0.80f, c.y + hy * 0.05f));
        pts.Add(new Vector2(c.x - hx * 0.50f, c.y - hy * 0.50f));
        pts.Add(new Vector2(c.x,              c.y - hy * 0.96f));
        pts.Add(new Vector2(c.x + hx * 0.50f, c.y - hy * 0.50f));
        pts.Add(new Vector2(c.x + hx * 0.80f, c.y + hy * 0.05f));
        pts.Add(new Vector2(c.x + hx * 0.85f, c.y + hy * 0.68f));
    }

    private void DrawStarIcon(VertexHelper vh, Rect rect)
    {
        Vector2 c = rect.center;
        float outerR = Mathf.Min(rect.width, rect.height) * 0.48f;
        float innerR = outerR * 0.44f;

        outerPoints.Clear();
        int points = 10;
        for (int i = 0; i < points; i++)
        {
            float angle = (Mathf.PI * 0.5f) + (i / (float)points) * Mathf.PI * 2f;
            float r = (i % 2 == 0) ? outerR : innerR;
            outerPoints.Add(new Vector2(c.x + Mathf.Cos(angle) * r, c.y + Mathf.Sin(angle) * r));
        }

        AddFanFromCenter(vh, c, outerPoints, rect, true, color);
    }

    private void AddFanFromCenter(VertexHelper vh, Vector2 center, List<Vector2> pts, Rect rect, bool applyGradient, Color flatColor)
    {
        int count = pts.Count;
        if (count < 3) return;

        int baseIndex = vh.currentVertCount;
        Color centerCol = applyGradient ? EvaluateFillColor(center, rect) : flatColor;
        AddVert(vh, center, centerCol);

        for (int i = 0; i < count; i++)
        {
            Color vCol = applyGradient ? EvaluateFillColor(pts[i], rect) : flatColor;
            AddVert(vh, pts[i], vCol);
        }

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            vh.AddTriangle(baseIndex, baseIndex + 1 + i, baseIndex + 1 + next);
        }
    }

    private void AddRingStrip(VertexHelper vh, List<Vector2> inner, List<Vector2> outer, Color stripColor)
    {
        int count = Mathf.Min(inner.Count, outer.Count);
        if (count < 3) return;

        int baseIndex = vh.currentVertCount;
        for (int i = 0; i < count; i++)
        {
            AddVert(vh, inner[i], stripColor);
            AddVert(vh, outer[i], stripColor);
        }

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            int i0 = baseIndex + i * 2;
            int i1 = baseIndex + i * 2 + 1;
            int n0 = baseIndex + next * 2;
            int n1 = baseIndex + next * 2 + 1;

            vh.AddTriangle(i0, i1, n1);
            vh.AddTriangle(i0, n1, n0);
        }
    }

    private static void AddVert(VertexHelper vh, Vector2 pos, Color col)
    {
        UIVertex vert = UIVertex.simpleVert;
        vert.position = new Vector3(pos.x, pos.y, 0f);
        vert.color = col;
        vert.uv0 = new Vector2(0.5f, 0.5f);
        vh.AddVert(vert);
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        SetVerticesDirty();
    }
#endif
}
