using UnityEngine;

/// <summary>
/// Hiệu ứng mảnh vỡ / tia sáng 3D nhẹ nhàng khi ăn Đồng xu, Vật phẩm hoặc va chạm chướng ngại.
/// Hoàn toàn bằng code, tự hủy gọn gàng sau 0.5 giây.
/// </summary>
public class SimpleBurstVFX : MonoBehaviour
{
    private Transform[] shards;
    private Vector3[] velocities;
    private float timer;
    private float duration = 0.48f;

    public static void Spawn(Vector3 position, Color color, int count = 9, float speed = 4.2f)
    {
        if (!Application.isPlaying) return;

        GameObject root = new GameObject("BurstVFX");
        root.transform.position = position;
        SimpleBurstVFX vfx = root.AddComponent<SimpleBurstVFX>();
        vfx.Init(color, count, speed);
    }

    private void Init(Color color, int count, float speed)
    {
        shards = new Transform[count];
        velocities = new Vector3[count];
        Material mat = RealisticMaterialFactory.CreateSolidLit(
            $"VFX_{color.r:F2}_{color.g:F2}_{color.b:F2}",
            color, 0.7f, 0.1f, color * 0.25f);

        for (int i = 0; i < count; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.transform.SetParent(transform, false);
            p.transform.localPosition = Vector3.zero;
            p.transform.localScale = Vector3.one * Random.Range(0.11f, 0.19f);
            p.transform.localRotation = Random.rotation;
            p.GetComponent<Renderer>().sharedMaterial = mat;

            Collider col = p.GetComponent<Collider>();
            if (col != null) Destroy(col);

            shards[i] = p.transform;
            Vector2 circle = Random.insideUnitCircle.normalized * Random.Range(0.45f, 1.0f);
            velocities[i] = new Vector3(circle.x * speed, Random.Range(2.2f, 4.6f), circle.y * speed);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);
        float scaleFactor = 1f - t;

        if (shards != null)
        {
            for (int i = 0; i < shards.Length; i++)
            {
                if (shards[i] == null) continue;
                velocities[i] += Vector3.down * (11.5f * Time.deltaTime);
                shards[i].position += velocities[i] * Time.deltaTime;
                shards[i].Rotate(260f * Time.deltaTime, 190f * Time.deltaTime, 0f);
                shards[i].localScale = Vector3.one * (0.16f * scaleFactor);
            }
        }

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
