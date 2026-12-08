using UnityEngine;

/// <summary>
/// Quản lý các bẫy nguy hiểm đặc trưng trên từng Bản đồ:
/// - LavaPool (Hố lửa dung nham sôi sục)
/// - SpikeTrap (Bàn chông gai thép 3D nhọn có thể trồi sụt theo nhịp)
/// </summary>
public class MapHazard : MonoBehaviour
{
    public enum HazardKind
    {
        LavaPool,
        SpikeTrap
    }

    public HazardKind hazardKind = HazardKind.LavaPool;

    [Header("Cấu hình Bẫy Gai Trồi Sụt")]
    public bool animatedCycle = true;
    public Transform movingSpikesRoot;
    public float cycleOffset = 0f;
    public float upHeight = 0.0f;
    public float retractedHeight = -0.52f;

    [Header("Hiệu ứng Dung nham")]
    public Renderer lavaSurfaceRenderer;

    public bool IsDangerousNow { get; private set; } = true;

    private static Mesh cachedPyramidSpikeMesh;

    void Start()
    {
        IsDangerousNow = true;
    }

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isPaused || GameManager.Instance.isGameOver))
            return;

        if (hazardKind == HazardKind.LavaPool)
        {
            IsDangerousNow = true;
            if (lavaSurfaceRenderer != null && lavaSurfaceRenderer.sharedMaterial != null)
            {
                // Dịch chuyển nhẹ vân dung nham nóng chảy
                Vector2 offset = new Vector2(Time.time * 0.06f, Mathf.Sin(Time.time * 0.8f) * 0.05f);
                Material mat = lavaSurfaceRenderer.material;
                mat.mainTextureOffset = offset;
                if (mat.HasProperty("_BaseMap"))
                    mat.SetTextureOffset("_BaseMap", offset);
            }
        }
        else if (hazardKind == HazardKind.SpikeTrap && animatedCycle && movingSpikesRoot != null)
        {
            // Chu kỳ 3.6 giây: 0..1.5s thu gai an toàn | 1.5..1.95s rung báo hiệu | 1.95..3.6s phóng gai sắc nhọn
            float t = (Time.time + cycleOffset) % 3.6f;
            Vector3 localPos = movingSpikesRoot.localPosition;

            if (t < 1.5f)
            {
                IsDangerousNow = false;
                localPos.y = Mathf.Lerp(localPos.y, retractedHeight, Time.deltaTime * 10f);
                localPos.x = 0f;
            }
            else if (t < 1.95f)
            {
                IsDangerousNow = false;
                localPos.y = Mathf.Lerp(localPos.y, retractedHeight + 0.14f, Time.deltaTime * 12f);
                localPos.x = Mathf.Sin(Time.time * 55f) * 0.035f; // Rung cảnh báo trước khi đâm lên
            }
            else
            {
                IsDangerousNow = true;
                localPos.y = Mathf.Lerp(localPos.y, upHeight, Time.deltaTime * 22f);
                localPos.x = 0f;
            }

            movingSpikesRoot.localPosition = localPos;
        }
    }

    /// <summary>
    /// Tạo Mesh hình chóp gai thép 4 cạnh sắc nhọn chân thực cho bẫy gai.
    /// </summary>
    public static Mesh GetSharpSpikeMesh()
    {
        if (cachedPyramidSpikeMesh != null) return cachedPyramidSpikeMesh;

        Mesh mesh = new Mesh();
        mesh.name = "ProceduralSteelSpike";

        Vector3 top = new Vector3(0f, 1f, 0f);
        Vector3 bl  = new Vector3(-0.5f, 0f, -0.5f);
        Vector3 br  = new Vector3( 0.5f, 0f, -0.5f);
        Vector3 fr  = new Vector3( 0.5f, 0f,  0.5f);
        Vector3 fl  = new Vector3(-0.5f, 0f,  0.5f);

        // Tách đỉnh riêng cho từng mặt tam giác để ánh sáng kim loại phản chiếu sắc cạnh (flat-shaded facets)
        Vector3[] verts = new Vector3[]
        {
            bl, top, br,
            br, top, fr,
            fr, top, fl,
            fl, top, bl,
            bl, br, fr,
            bl, fr, fl
        };

        int[] tris = new int[verts.Length];
        for (int i = 0; i < tris.Length; i++) tris[i] = i;

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        cachedPyramidSpikeMesh = mesh;
        return cachedPyramidSpikeMesh;
    }
}
