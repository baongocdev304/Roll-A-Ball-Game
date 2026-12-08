using UnityEngine;

/// <summary>
/// Điều khiển vật phẩm tự xoay tròn kết hợp lơ lửng nhẹ nhàng (Bobbing) trong không gian 3D.
/// Dùng cho cả Tinh thể năng lượng (CrystalPickup) và Khiên bảo vệ (ShieldPowerUp).
/// </summary>
public class Rotator : MonoBehaviour
{
    public enum ItemType
    {
        CrystalPickup,
        ShieldPowerUp
    }

    [Header("Loại vật phẩm")]
    public ItemType itemType = ItemType.CrystalPickup;

    [Header("Tốc độ xoay 3 trục (X, Y, Z)")]
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    [Header("Hiệu ứng Lơ lửng Nhấp nhô")]
    public bool enableBobbing = true;
    public float bobAmplitude = 0.12f;
    public float bobFrequency = 2.4f;

    private Vector3 basePosition;
    private float phaseOffset;

    void Start()
    {
        basePosition = transform.position;
        phaseOffset = (basePosition.x + basePosition.z) * 0.65f;
    }

    void Update()
    {
        // Xoay khối 3D mượt mà theo thời gian thực
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);

        // Hiệu ứng nhấp nhô tạo cảm giác vật phẩm năng lượng lơ lửng
        if (enableBobbing)
        {
            float offsetY = Mathf.Sin(Time.time * bobFrequency + phaseOffset) * bobAmplitude;
            transform.position = new Vector3(basePosition.x, basePosition.y + offsetY, basePosition.z);
        }
    }
}
