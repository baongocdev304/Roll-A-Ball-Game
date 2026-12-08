using UnityEngine;

/// <summary>
/// Điều khiển Camera góc nhìn thứ 3:
/// - Khi ở Menu chính / Cửa hàng / Chọn Map: Xoay vòng nhẹ nhàng ngắm toàn cảnh sân đấu 3D và quả bóng.
/// - Khi vào trận chơi: Bám mượt theo quả bóng kèm phản hồi rung nhẹ chân thực khi va chạm.
/// </summary>
public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [Header("Mục tiêu cần bám theo (Quả cầu Player)")]
    public Transform target;

    [Header("Khoảng cách khi Chơi")]
    public Vector3 offset = new Vector3(0f, 10.5f, -10.2f);
    public float smoothSpeed = 11f;

    [Header("Xoay toàn cảnh khi ở Menu")]
    public float menuOrbitRadius = 13.5f;
    public float menuOrbitHeight = 9.5f;
    public float menuOrbitSpeed = 11f;

    private float orbitAngleDeg = -90f;
    private float shakeIntensity = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (target == null)
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) target = pc.transform;
        }
    }

    public void TriggerShake(float intensity = 0.25f)
    {
        if (!GameDataCatalog.GetCameraShakeEnabled()) return;
        shakeIntensity = Mathf.Max(shakeIntensity, intensity);
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        bool inMenu = (GameManager.Instance != null && !GameManager.Instance.isPlayingMatch);

        if (inMenu)
        {
            orbitAngleDeg += menuOrbitSpeed * dt;
            float rad = orbitAngleDeg * Mathf.Deg2Rad;
            Vector3 focus = (target != null) ? target.position : new Vector3(0f, 0.5f, 0f);
            Vector3 desiredOrbitPos = new Vector3(
                Mathf.Cos(rad) * menuOrbitRadius,
                menuOrbitHeight,
                Mathf.Sin(rad) * menuOrbitRadius
            );

            transform.position = Vector3.Lerp(transform.position, desiredOrbitPos, 1f - Mathf.Exp(-5f * dt));
            transform.LookAt(focus + new Vector3(0f, 0.2f, 0f));
            return;
        }

        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        if (shakeIntensity > 0.005f)
        {
            desiredPos += Random.insideUnitSphere * shakeIntensity;
            shakeIntensity = Mathf.MoveTowards(shakeIntensity, 0f, dt * 1.8f);
        }

        float followFactor = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPos, followFactor);

        Vector3 lookDir = target.position - transform.position;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, followFactor);
        }
    }
}
