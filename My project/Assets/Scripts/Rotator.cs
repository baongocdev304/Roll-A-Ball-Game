using UnityEngine;

/// <summary>
/// Điều khiển vật phẩm tự xoay tròn và nhấp nhô nhẹ trong không gian 3D.
/// Hỗ trợ: Vật phẩm mục tiêu (CrystalPickup), Đồng xu vàng (GoldCoin) và Khiên bảo vệ (ShieldPowerUp).
/// </summary>
public class Rotator : MonoBehaviour
{
    public enum ItemType
    {
        CrystalPickup,
        ShieldPowerUp,
        GoldCoin
    }

    [Header("Loại vật phẩm")]
    public ItemType itemType = ItemType.CrystalPickup;

    [Header("Giá trị thưởng")]
    public int coinReward = 5;

    [Header("Tốc độ xoay 3 trục (X, Y, Z)")]
    public Vector3 rotationSpeed = new Vector3(15f, 45f, 30f);

    [Header("Hiệu ứng nhấp nhô")]
    public bool enableBobbing = true;
    public float bobAmplitude = 0.10f;
    public float bobFrequency = 2.5f;

    private Vector3 basePosition;
    private float phaseOffset;

    void Start()
    {
        basePosition = transform.position;
        phaseOffset = (basePosition.x * 0.7f + basePosition.z * 0.9f);
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);

        if (enableBobbing)
        {
            float dy = Mathf.Sin(Time.time * bobFrequency + phaseOffset) * bobAmplitude;
            transform.position = new Vector3(basePosition.x, basePosition.y + dy, basePosition.z);
        }
    }
}
