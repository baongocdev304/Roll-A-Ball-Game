using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Điều khiển Quả bóng 3D thực tế:
/// - Hiển thị đúng chất liệu & vân bóng đã mua/chọn trong Shop (nhìn rõ vòng lăn vật lý).
/// - Nhận điều khiển từ Bàn phím (WASD / Phím mũi tên) hoặc Cần gạt cảm ứng (Virtual Joystick).
/// - Xử lý ăn Vật phẩm, Đồng xu vàng, Khiên bảo vệ và va chạm Chướng ngại vật / Hố lửa / Bẫy gai.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Thông số Di chuyển Vật lý")]
    public float moveSpeed = 13.5f;
    public Vector3 spawnPoint = new Vector3(0f, 0.5f, 0f);

    [Header("Thông số Khiên Bảo Vệ")]
    public float shieldDuration = 5.0f;
    public bool isShieldActive = false;
    private float shieldTimer = 0f;

    [Header("Màu dự phòng (tương thích Scene cũ)")]
    public Color normalColor = new Color(0.84f, 0.18f, 0.16f);
    public Color shieldColor = new Color(0.20f, 0.66f, 0.96f);

    private Rigidbody rb;
    private Renderer playerRenderer;
    private Transform shieldVisualRoot;
    private float moveHorizontal;
    private float moveVertical;
    private float hitCooldownTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }
        playerRenderer = GetComponent<Renderer>();
    }

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (playerRenderer == null) playerRenderer = GetComponent<Renderer>();

        EnsureShieldVisual();
        ApplySelectedBallSkin();
    }

    /// <summary>
    /// Áp dụng Texture & Vật liệu PBR thực tế của loại bóng người chơi đang trang bị.
    /// </summary>
    public void ApplySelectedBallSkin()
    {
        if (playerRenderer == null) playerRenderer = GetComponent<Renderer>();
        if (playerRenderer == null) return;

        BallSkinDefinition skin = GameDataCatalog.GetBallSkin(GameDataCatalog.GetSelectedBallId());
        playerRenderer.sharedMaterial = RealisticMaterialFactory.GetBallMaterial(skin);
    }

    public void ResetBallToSpawn()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        DeactivateShield();
        hitCooldownTimer = 0.5f;
        moveHorizontal = 0f;
        moveVertical = 0f;

        transform.position = spawnPoint;
        transform.rotation = Quaternion.identity;

        if (rb != null && !rb.isKinematic)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
            rb.angularVelocity = Vector3.zero;
        }
    }

    void Update()
    {
        if (hitCooldownTimer > 0f)
            hitCooldownTimer -= Time.deltaTime;

        // Khi đang ở Menu Chính / Shop: xoay nhẹ quả bóng trên bệ trung tâm để người chơi ngắm rõ vân bóng 3D
        if (GameManager.Instance != null && !GameManager.Instance.isPlayingMatch)
        {
            moveHorizontal = 0f;
            moveVertical = 0f;
            transform.position = spawnPoint;
            transform.Rotate(new Vector3(14f, 48f, 8f) * Time.unscaledDeltaTime, Space.World);
            return;
        }

        if (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isPaused))
        {
            moveHorizontal = 0f;
            moveVertical = 0f;
            return;
        }

        ReadPlayerInput();

        // Đếm ngược thời gian Khiên bảo vệ
        if (isShieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateUI(true, Mathf.Max(0f, shieldTimer));
            }

            if (shieldTimer <= 0f)
            {
                DeactivateShield();
            }
        }

        // Rơi khỏi sàn
        if (transform.position.y < -3.0f)
        {
            TakeHazardDamage("Bóng rơi khỏi sàn đấu!");
        }
    }

    void LateUpdate()
    {
        if (shieldVisualRoot != null && isShieldActive)
        {
            // Giữ vòng khiên quay ngang ổn định quanh tâm quả bóng thay vì lộn nhào theo góc lăn
            shieldVisualRoot.position = transform.position;
            shieldVisualRoot.rotation = Quaternion.Euler(0f, Time.time * 160f, 0f);

            float pulse = (shieldTimer < 1.5f)
                ? 1.0f + 0.12f * Mathf.Sin(Time.time * 22f)
                : 1.0f + 0.04f * Mathf.Sin(Time.time * 5f);
            shieldVisualRoot.localScale = Vector3.one * pulse;
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && (!GameManager.Instance.isPlayingMatch || GameManager.Instance.isGameOver || GameManager.Instance.isPaused))
            return;

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        if (movement.sqrMagnitude > 0.0001f)
        {
            rb.AddForce(movement * moveSpeed);
            // Bổ sung mô-men xoắn tự nhiên để vân bóng lăn chân thực ngay cả trên mặt băng ít ma sát
            Vector3 rollTorque = new Vector3(movement.z, 0f, -movement.x) * (moveSpeed * 0.45f);
            rb.AddTorque(rollTorque);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && (!GameManager.Instance.isPlayingMatch || GameManager.Instance.isGameOver))
            return;

        Rotator item = other.GetComponent<Rotator>();
        if (item != null)
        {
            Vector3 fxPos = other.transform.position;
            if (item.itemType == Rotator.ItemType.CrystalPickup)
            {
                other.gameObject.SetActive(false);
                SimpleBurstVFX.Spawn(fxPos, new Color(0.22f, 0.88f, 0.42f), 9, 4.2f);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.CollectPickup(10, item.coinReward);
                }
            }
            else if (item.itemType == Rotator.ItemType.GoldCoin)
            {
                other.gameObject.SetActive(false);
                SimpleBurstVFX.Spawn(fxPos, new Color(1.00f, 0.82f, 0.16f), 10, 4.5f);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.CollectBonusCoin(item.coinReward);
                }
            }
            else if (item.itemType == Rotator.ItemType.ShieldPowerUp)
            {
                other.gameObject.SetActive(false);
                SimpleBurstVFX.Spawn(fxPos, new Color(0.25f, 0.72f, 1.00f), 10, 4.4f);
                ActivateShield();
            }
            return;
        }

        HandleHazardContact(other);
    }

    void OnTriggerStay(Collider other)
    {
        if (GameManager.Instance != null && (!GameManager.Instance.isPlayingMatch || GameManager.Instance.isGameOver))
            return;

        // Kiểm tra trường hợp bóng đang đứng sẵn trên bàn chông đúng lúc gai phóng lên
        HandleHazardContact(other);
    }

    private void HandleHazardContact(Collider other)
    {
        MapHazard hazard = other.GetComponent<MapHazard>();
        if (hazard == null || !hazard.IsDangerousNow) return;

        if (isShieldActive)
        {
            if (hazard.hazardKind == MapHazard.HazardKind.SpikeTrap)
            {
                SimpleBurstVFX.Spawn(other.transform.position + Vector3.up * 0.3f, new Color(0.75f, 0.82f, 0.90f), 10, 4.8f);
                other.gameObject.SetActive(false);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.NotifyShieldBlockedHazard("Khiên đã phá vỡ Bẫy Gai!");
                }
            }
            return; // Khi đang bật Khiên, lăn qua Hố Lửa an toàn!
        }

        string msg = (hazard.hazardKind == MapHazard.HazardKind.LavaPool)
            ? "Bỏng dung nham! Mất 1 mạng"
            : "Trúng bẫy gai nhọn! Mất 1 mạng";
        TakeHazardDamage(msg);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (GameManager.Instance != null && (!GameManager.Instance.isPlayingMatch || GameManager.Instance.isGameOver))
            return;

        ObstaclePatrol obstacle = collision.gameObject.GetComponent<ObstaclePatrol>();
        if (obstacle != null)
        {
            if (isShieldActive)
            {
                SimpleBurstVFX.Spawn(collision.transform.position, new Color(0.85f, 0.62f, 0.30f), 12, 5.2f);
                collision.gameObject.SetActive(false);
                if (CameraController.Instance != null) CameraController.Instance.TriggerShake(0.18f);
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.NotifyShieldBlockedHazard("Húc vỡ chướng ngại vật! +15 Điểm");
                }
            }
            else
            {
                TakeHazardDamage("Va phải chướng ngại vật! Mất 1 mạng");
            }
        }
    }

    private void TakeHazardDamage(string reason)
    {
        if (hitCooldownTimer > 0f) return;
        hitCooldownTimer = 0.85f;

        SimpleBurstVFX.Spawn(transform.position, new Color(0.95f, 0.30f, 0.20f), 11, 4.8f);
        if (CameraController.Instance != null)
        {
            CameraController.Instance.TriggerShake(0.32f);
        }

        transform.position = spawnPoint;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif
        rb.angularVelocity = Vector3.zero;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseLife(reason);
        }
    }

    private void EnsureShieldVisual()
    {
        Transform existing = transform.Find("ShieldRingVisual");
        if (existing != null)
        {
            shieldVisualRoot = existing;
            shieldVisualRoot.gameObject.SetActive(isShieldActive);
            return;
        }

        GameObject holder = new GameObject("ShieldRingVisual");
        holder.transform.SetParent(transform, false);
        holder.transform.localPosition = Vector3.zero;

        Material ringMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_PlayerShieldRing", new Color(0.22f, 0.72f, 1.00f), 0.90f, 0.30f, new Color(0.08f, 0.28f, 0.48f));
        Material goldStudMat = RealisticMaterialFactory.CreateSolidLit(
            "Mat_PlayerShieldStud", new Color(1.00f, 0.82f, 0.22f), 0.85f, 0.75f);

        int segments = 10;
        float radius = 0.74f;
        for (int i = 0; i < segments; i++)
        {
            float a = (i / (float)segments) * Mathf.PI * 2f;
            GameObject node = GameObject.CreatePrimitive((i % 2 == 0) ? PrimitiveType.Cube : PrimitiveType.Sphere);
            node.name = $"ShieldPlate_{i}";
            node.transform.SetParent(holder.transform, false);
            node.transform.localPosition = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            node.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            node.transform.localScale = (i % 2 == 0) ? new Vector3(0.10f, 0.20f, 0.28f) : new Vector3(0.15f, 0.15f, 0.15f);
            node.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? ringMat : goldStudMat;

            Collider col = node.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }
        }

        shieldVisualRoot = holder.transform;
        shieldVisualRoot.gameObject.SetActive(false);
    }

    private void ActivateShield()
    {
        EnsureShieldVisual();
        isShieldActive = true;
        shieldTimer = shieldDuration;
        if (shieldVisualRoot != null) shieldVisualRoot.gameObject.SetActive(true);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.NotifyShieldActivated(shieldDuration);
        }
    }

    private void DeactivateShield()
    {
        isShieldActive = false;
        shieldTimer = 0f;
        if (shieldVisualRoot != null) shieldVisualRoot.gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateUI(false, 0f);
        }
    }

    private void ReadPlayerInput()
    {
        moveHorizontal = 0f;
        moveVertical = 0f;

        if (VirtualJoystick.Instance != null && VirtualJoystick.Instance.InputVector.sqrMagnitude > 0.001f)
        {
            moveHorizontal = VirtualJoystick.Instance.InputVector.x;
            moveVertical = VirtualJoystick.Instance.InputVector.y;
            return;
        }

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveHorizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveHorizontal += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveVertical -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveVertical += 1f;
            if (moveHorizontal != 0f && moveVertical != 0f)
            {
                Vector2 norm = new Vector2(moveHorizontal, moveVertical).normalized;
                moveHorizontal = norm.x;
                moveVertical = norm.y;
            }
            return;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        moveHorizontal = Input.GetAxis("Horizontal");
        moveVertical = Input.GetAxis("Vertical");
#endif
    }
}
