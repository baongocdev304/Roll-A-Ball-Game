#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Script tự động dựng toàn bộ màn chơi Roll-A-Ball 3D phiên bản giao diện Neon Sci-Fi hiện đại
/// (HUD kính mờ bo góc, Thanh tiến độ, Tim mạng sống, Cần gạt cảm ứng tròn Neon, Bảng Kết quả & Tạm dừng).
/// Menu: Tools -> Build Roll-A-Ball Game
/// </summary>
public class RollABallSceneBuilder : EditorWindow
{
    [MenuItem("Tools/Build Roll-A-Ball Game", false, 1)]
    public static void BuildCompleteScene()
    {
        CleanupOldObjects();

        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }

        // Khởi tạo bộ vật liệu Neon Sci-Fi có độ bóng và phát sáng nhẹ
        Material groundMat     = CreateOrLoadMaterial("GroundMat",     new Color(0.09f, 0.12f, 0.19f), 0.48f, 0.18f, 0.0f);
        Material gridLineMat   = CreateOrLoadMaterial("GridLineMat",   new Color(0.14f, 0.28f, 0.42f), 0.60f, 0.10f, 0.30f);
        Material wallMat       = CreateOrLoadMaterial("WallMat",       new Color(0.16f, 0.21f, 0.31f), 0.65f, 0.38f, 0.0f);
        Material wallNeonMat   = CreateOrLoadMaterial("WallNeonMat",   new Color(0.05f, 0.88f, 0.80f), 0.85f, 0.20f, 0.90f);
        Material playerMat     = CreateOrLoadMaterial("PlayerMat",     new Color(0.00f, 0.88f, 0.78f), 0.88f, 0.30f, 0.45f);
        Material pickupMat     = CreateOrLoadMaterial("PickupMat",     new Color(1.00f, 0.76f, 0.12f), 0.90f, 0.25f, 0.80f);
        Material shieldMat     = CreateOrLoadMaterial("ShieldMat",     new Color(0.18f, 0.65f, 1.00f), 0.92f, 0.20f, 0.90f);
        Material enemyMat      = CreateOrLoadMaterial("EnemyMat",      new Color(0.92f, 0.18f, 0.26f), 0.75f, 0.30f, 0.60f);
        Material enemyArmorMat = CreateOrLoadMaterial("EnemyArmorMat", new Color(0.12f, 0.14f, 0.20f), 0.78f, 0.55f, 0.0f);
        Material trailMat      = CreateOrLoadTrailMaterial("PlayerTrailMat");

        // 1. Môi trường Đấu trường Neon (Sàn, Lưới trang trí, 4 Tường viền sáng & Ánh sáng)
        GameObject envRoot = BuildEnvironment(groundMat, gridLineMat, wallMat, wallNeonMat);
        ConfigureSceneAtmosphere(envRoot.transform);

        // 2. Nhân vật chính (Player + Vệt đuôi sáng Trail + Hào quang Khiên 3D)
        GameObject player = BuildPlayer(playerMat, shieldMat, trailMat);

        // 3. 10 Khối Tinh thể Năng lượng kép + 2 Khiên Bảo Vệ có vòng quỹ đạo
        int totalCrystals = 10;
        BuildPickups(totalCrystals, pickupMat, shieldMat);

        // 4. 4 Chướng ngại vật tuần tra kiểu Rào chắn Năng lượng
        GameObject obstaclesRoot = new GameObject("Obstacles_Container");
        CreateObstacle("Obstacle_North", new Vector3(-5f, 0.5f, 4.5f), new Vector3(5f, 0.5f, 4.5f), new Vector3(1.8f, 1f, 0.6f), 3.5f, enemyMat, enemyArmorMat, obstaclesRoot.transform);
        CreateObstacle("Obstacle_South", new Vector3(5f, 0.5f, -4.5f), new Vector3(-5f, 0.5f, -4.5f), new Vector3(1.8f, 1f, 0.6f), 4.5f, enemyMat, enemyArmorMat, obstaclesRoot.transform);
        CreateObstacle("Obstacle_West",  new Vector3(-4.5f, 0.5f, -4f), new Vector3(-4.5f, 0.5f, 4f), new Vector3(0.6f, 1f, 1.8f), 2.8f, enemyMat, enemyArmorMat, obstaclesRoot.transform);
        CreateObstacle("Obstacle_East",  new Vector3(4.5f, 0.5f, 4f),  new Vector3(4.5f, 0.5f, -4f), new Vector3(0.6f, 1f, 1.8f), 5.0f, enemyMat, enemyArmorMat, obstaclesRoot.transform);

        // 5. Camera & Phông nền không gian tối sâu làm nổi bật giao diện Neon
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
        }
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = new Color(0.04f, 0.06f, 0.11f, 1f);
        mainCam.transform.position = new Vector3(0f, 10.5f, -10.5f);
        mainCam.transform.LookAt(player.transform.position);

        CameraController camCtrl = mainCam.GetComponent<CameraController>();
        if (camCtrl == null) camCtrl = mainCam.gameObject.AddComponent<CameraController>();
        camCtrl.target = player.transform;
        camCtrl.offset = new Vector3(0f, 10.5f, -10.5f);
        camCtrl.smoothSpeed = 12f;

        // 6. Giao diện UI Hiện đại (Thẻ HUD bo góc, Thanh tiến độ, Tim mạng sống, Cần gạt tròn Neon, Modal)
        SetupUIAndGameManager(totalCrystals);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();

        Debug.Log("✅ Đã dựng xong màn chơi Roll-A-Ball 3D với giao diện Neon Sci-Fi mới! Hãy bấm nút PLAY (▶).");
        EditorUtility.DisplayDialog(
            "Hoàn tất nâng cấp Giao diện Roll-A-Ball!",
            "Đã tự động tạo xong:\n" +
            "- Sân đấu Neon Sci-Fi, vệt đuôi bóng & hào quang Khiên 3D\n" +
            "- HUD thẻ kính mờ bo góc, thanh tiến độ Tinh thể & Khiên\n" +
            "- Đồng hồ thời gian, dãy Trái tim mạng sống, thông báo nổi Toast\n" +
            "- Cần gạt cảm ứng tròn Neon (Virtual Joystick) có đèn chỉ hướng\n" +
            "- Nút Tạm dừng & Bảng Kết quả chuyển động mượt!\n\n" +
            "Bấm nút Play (▶) phía trên để trải nghiệm ngay!",
            "Bắt đầu ngay");
    }

    private static void CleanupOldObjects()
    {
        string[] namesToRemove = {
            "RollABall_Environment",
            "Player",
            "Pickups_Container",
            "Obstacles_Container",
            "GameManager",
            "GameCanvas",
            "EventSystem"
        };

        foreach (string objName in namesToRemove)
        {
            GameObject existing = GameObject.Find(objName);
            while (existing != null)
            {
                DestroyImmediate(existing);
                existing = GameObject.Find(objName);
            }
        }
    }

    // =========================================================================
    // DỰNG MÔI TRƯỜNG 3D & HIỆU ỨNG VẬT LIỆU
    // =========================================================================

    private static GameObject BuildEnvironment(Material groundMat, Material gridMat, Material wallMat, Material neonMat)
    {
        GameObject envRoot = new GameObject("RollABall_Environment");

        // Mặt sàn vật lý chính
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(envRoot.transform);
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(22f, 1f, 22f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Các đường kẻ lưới trang trí trên mặt sàn (không có Collider để không cản lăn bóng)
        Transform gridRoot = new GameObject("Arena_FloorDecor").transform;
        gridRoot.SetParent(envRoot.transform);
        float[] gridCoords = { -7.5f, -3.75f, 0f, 3.75f, 7.5f };
        for (int i = 0; i < gridCoords.Length; i++)
        {
            float c = gridCoords[i];
            CreateDecorPrimitive(PrimitiveType.Cube, $"GridLine_X_{i}", new Vector3(c, 0.004f, 0f), new Vector3(0.06f, 0.008f, 21f), gridMat, gridRoot);
            CreateDecorPrimitive(PrimitiveType.Cube, $"GridLine_Z_{i}", new Vector3(0f, 0.004f, c), new Vector3(21f, 0.008f, 0.06f), gridMat, gridRoot);
        }

        // Đế phát sáng tâm hồi sinh (Spawn Pad)
        CreateDecorPrimitive(PrimitiveType.Cylinder, "SpawnPad_Outer", new Vector3(0f, 0.006f, 0f), new Vector3(2.2f, 0.006f, 2.2f), neonMat, gridRoot);
        CreateDecorPrimitive(PrimitiveType.Cylinder, "SpawnPad_Inner", new Vector3(0f, 0.009f, 0f), new Vector3(1.85f, 0.006f, 1.85f), groundMat, gridRoot);

        // 4 Bức tường bao kèm thanh viền sáng Neon trên đỉnh
        CreateWallWithNeonTrim("Wall_North", new Vector3(0f, 0.75f, 10.75f),  new Vector3(22f, 1.5f, 0.5f), wallMat, neonMat, envRoot.transform);
        CreateWallWithNeonTrim("Wall_South", new Vector3(0f, 0.75f, -10.75f), new Vector3(22f, 1.5f, 0.5f), wallMat, neonMat, envRoot.transform);
        CreateWallWithNeonTrim("Wall_East",  new Vector3(10.75f, 0.75f, 0f),  new Vector3(0.5f, 1.5f, 22f), wallMat, neonMat, envRoot.transform);
        CreateWallWithNeonTrim("Wall_West",  new Vector3(-10.75f, 0.75f, 0f), new Vector3(0.5f, 1.5f, 22f), wallMat, neonMat, envRoot.transform);

        // 4 Trụ đèn góc sân đấu
        Vector3[] corners = {
            new Vector3(10.75f, 0.95f, 10.75f),
            new Vector3(-10.75f, 0.95f, 10.75f),
            new Vector3(10.75f, 0.95f, -10.75f),
            new Vector3(-10.75f, 0.95f, -10.75f)
        };
        for (int i = 0; i < corners.Length; i++)
        {
            CreateDecorPrimitive(PrimitiveType.Cube, $"CornerPillar_{i + 1}", corners[i], new Vector3(0.75f, 1.9f, 0.75f), wallMat, envRoot.transform);
            CreateDecorPrimitive(PrimitiveType.Cube, $"CornerBeacon_{i + 1}", corners[i] + new Vector3(0f, 1.0f, 0f), new Vector3(0.45f, 0.15f, 0.45f), neonMat, envRoot.transform);
        }

        return envRoot;
    }

    private static void ConfigureSceneAtmosphere(Transform envParent)
    {
        RenderSettings.ambientLight = new Color(0.22f, 0.27f, 0.38f);

        Light dirLight = Object.FindFirstObjectByType<Light>();
        if (dirLight == null || dirLight.type != LightType.Directional)
        {
            GameObject lightObj = new GameObject("Arena_DirectionalLight");
            lightObj.transform.SetParent(envParent);
            dirLight = lightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
        }
        dirLight.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        dirLight.color = new Color(0.95f, 0.97f, 1.0f);
        dirLight.intensity = 1.15f;
        dirLight.shadows = LightShadows.Soft;
    }

    private static GameObject BuildPlayer(Material playerMat, Material shieldMat, Material trailMat)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;

        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1.0f;
#if UNITY_6000_0_OR_NEWER
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
#else
        rb.drag = 0.5f;
        rb.angularDrag = 0.5f;
#endif

        // Vệt sáng đuôi bóng (TrailRenderer)
        TrailRenderer trail = player.AddComponent<TrailRenderer>();
        trail.time = 0.35f;
        trail.startWidth = 0.42f;
        trail.endWidth = 0.0f;
        trail.minVertexDistance = 0.05f;
        trail.numCapVertices = 4;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.sharedMaterial = trailMat;
        trail.startColor = new Color(0.0f, 0.88f, 0.78f, 0.72f);
        trail.endColor = new Color(0.0f, 0.88f, 0.78f, 0.0f);

        // Vòng hào quang Khiên 3D (2 vòng hạt năng lượng quay chéo quanh bóng khi bật Khiên)
        GameObject auraRoot = new GameObject("ShieldAura_Visual");
        auraRoot.transform.SetParent(player.transform, false);
        auraRoot.transform.localPosition = Vector3.zero;

        int ringNodes = 12;
        float ringRadius = 0.76f;
        for (int r = 0; r < 2; r++)
        {
            GameObject ringHolder = new GameObject($"EnergyRing_{r + 1}");
            ringHolder.transform.SetParent(auraRoot.transform, false);
            ringHolder.transform.localRotation = Quaternion.Euler(r == 0 ? 25f : -35f, 0f, r == 0 ? -20f : 30f);

            for (int i = 0; i < ringNodes; i++)
            {
                float angle = (i / (float)ringNodes) * Mathf.PI * 2f;
                Vector3 localPos = new Vector3(Mathf.Cos(angle) * ringRadius, 0f, Mathf.Sin(angle) * ringRadius);
                GameObject seg = CreateDecorPrimitive(PrimitiveType.Cube, $"Node_{i}", Vector3.zero, new Vector3(0.08f, 0.08f, 0.26f), shieldMat, ringHolder.transform);
                seg.transform.localPosition = localPos;
                seg.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            }
        }
        auraRoot.SetActive(false);

        PlayerController playerCtrl = player.AddComponent<PlayerController>();
        playerCtrl.moveSpeed = 12f;
        playerCtrl.spawnPoint = new Vector3(0f, 0.5f, 0f);
        playerCtrl.shieldAuraVisual = auraRoot.transform;
        playerCtrl.playerTrail = trail;

        return player;
    }

    private static void BuildPickups(int totalCrystals, Material pickupMat, Material shieldMat)
    {
        GameObject pickupsRoot = new GameObject("Pickups_Container");
        float radius = 7.5f;

        for (int i = 0; i < totalCrystals; i++)
        {
            float angle = i * Mathf.PI * 2f / totalCrystals;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * radius, 0.65f, Mathf.Sin(angle) * radius);

            GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pickup.name = $"Crystal_Pickup_{i + 1}";
            pickup.transform.SetParent(pickupsRoot.transform);
            pickup.transform.position = pos;
            pickup.transform.localScale = new Vector3(0.56f, 0.56f, 0.56f);
            pickup.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
            pickup.GetComponent<Renderer>().sharedMaterial = pickupMat;

            // Lõi tinh thể kép đan chéo tạo hình khối sao đá quý
            GameObject innerCore = CreateDecorPrimitive(PrimitiveType.Cube, "CrystalCore", Vector3.zero, new Vector3(0.76f, 0.76f, 0.76f), pickupMat, pickup.transform);
            innerCore.transform.localPosition = Vector3.zero;
            innerCore.transform.localRotation = Quaternion.Euler(35f, 45f, 0f);

            BoxCollider col = pickup.GetComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(1.25f, 1.25f, 1.25f);

            Rotator rot = pickup.AddComponent<Rotator>();
            rot.itemType = Rotator.ItemType.CrystalPickup;
            rot.rotationSpeed = new Vector3(18f, 42f, 28f);
        }

        Vector3[] shieldPositions = new Vector3[]
        {
            new Vector3(-4.5f, 0.68f, 0f),
            new Vector3(4.5f, 0.68f, 0f)
        };

        for (int i = 0; i < shieldPositions.Length; i++)
        {
            GameObject shield = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shield.name = $"Shield_PowerUp_{i + 1}";
            shield.transform.SetParent(pickupsRoot.transform);
            shield.transform.position = shieldPositions[i];
            shield.transform.localScale = new Vector3(0.60f, 0.60f, 0.60f);
            shield.GetComponent<Renderer>().sharedMaterial = shieldMat;

            // Vành đai năng lượng bao quanh vật phẩm Khiên
            GameObject orbitBand = CreateDecorPrimitive(PrimitiveType.Cylinder, "ShieldOrbitBand", Vector3.zero, new Vector3(1.55f, 0.05f, 1.55f), shieldMat, shield.transform);
            orbitBand.transform.localPosition = Vector3.zero;
            orbitBand.transform.localRotation = Quaternion.Euler(28f, 0f, 22f);

            SphereCollider sCol = shield.GetComponent<SphereCollider>();
            sCol.isTrigger = true;
            sCol.radius = 0.72f;

            Rotator sRot = shield.AddComponent<Rotator>();
            sRot.itemType = Rotator.ItemType.ShieldPowerUp;
            sRot.rotationSpeed = new Vector3(15f, 95f, 15f);
        }
    }

    private static Material CreateOrLoadMaterial(string matName, Color color, float smoothness, float metallic, float emissionIntensity)
    {
        string path = $"Assets/Materials/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        mat.color = color;
        if (mat.HasProperty("_BaseColor"))  mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", metallic);

        if (emissionIntensity > 0f && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.SetColor("_EmissionColor", color * emissionIntensity);
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateOrLoadTrailMaterial(string matName)
    {
        string path = $"Assets/Materials/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = Color.white;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void CreateWallWithNeonTrim(string name, Vector3 pos, Vector3 scale, Material wallMat, Material neonMat, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = wallMat;

        Vector3 trimPos = pos + new Vector3(0f, scale.y * 0.5f + 0.04f, 0f);
        Vector3 trimScale = new Vector3(
            scale.x > 1f ? scale.x : scale.x * 0.45f,
            0.08f,
            scale.z > 1f ? scale.z : scale.z * 0.45f
        );
        CreateDecorPrimitive(PrimitiveType.Cube, $"{name}_NeonTrim", trimPos, trimScale, neonMat, parent);
    }

    private static void CreateObstacle(string name, Vector3 ptA, Vector3 ptB, Vector3 scale, float speed, Material coreMat, Material armorMat, Transform parent)
    {
        GameObject obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obs.name = name;
        obs.transform.SetParent(parent);
        obs.transform.position = ptA;
        obs.transform.localScale = scale;
        obs.GetComponent<Renderer>().sharedMaterial = coreMat;

        // Đầu bọc kim loại tối ở 2 bên rào chắn tạo dáng thiết bị tuần tra Sci-Fi
        bool horizontalLong = scale.x >= scale.z;
        Vector3 capLocalScale = horizontalLong ? new Vector3(0.16f, 1.08f, 1.18f) : new Vector3(1.18f, 1.08f, 0.16f);
        Vector3 capOffset     = horizontalLong ? new Vector3(0.44f, 0f, 0f) : new Vector3(0f, 0f, 0.44f);

        GameObject capA = CreateDecorPrimitive(PrimitiveType.Cube, "ArmorCap_A", Vector3.zero, capLocalScale, armorMat, obs.transform);
        capA.transform.localPosition = capOffset;
        GameObject capB = CreateDecorPrimitive(PrimitiveType.Cube, "ArmorCap_B", Vector3.zero, capLocalScale, armorMat, obs.transform);
        capB.transform.localPosition = -capOffset;

        ObstaclePatrol patrol = obs.AddComponent<ObstaclePatrol>();
        patrol.pointA = ptA;
        patrol.pointB = ptB;
        patrol.speed = speed;
    }

    private static GameObject CreateDecorPrimitive(PrimitiveType type, string name, Vector3 worldPos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.position = worldPos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;

        Collider col = obj.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);
        return obj;
    }

    // =========================================================================
    // DỰNG HỆ THỐNG GIAO DIỆN UI HIỆN ĐẠI (HUD, JOYSTICK TRÒN NEON, MODAL)
    // =========================================================================

    private static void SetupUIAndGameManager(int totalCrystals)
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        esObj.AddComponent<InputSystemUIInputModule>();
#else
        esObj.AddComponent<StandaloneInputModule>();
#endif

        GameObject canvasObj = new GameObject("GameCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // 0. Lớp phủ nháy màu phản hồi toàn màn hình (Screen Flash)
        GameObject flashObj = new GameObject("ScreenFlashOverlay");
        flashObj.transform.SetParent(canvasObj.transform, false);
        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.color = Color.clear;
        flashImg.raycastTarget = false;
        StretchFullScreen(flashObj.GetComponent<RectTransform>());

        // 1. Thẻ HUD Góc Trên Trái: Điểm số & Thanh tiến độ Tinh thể
        UIShapeGraphic scoreCard = CreateRoundedCard(
            "HUD_ScoreCard", canvasObj.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -20f), new Vector2(336f, 96f),
            new Color(0.08f, 0.12f, 0.22f, 0.88f), new Color(0.05f, 0.08f, 0.15f, 0.92f),
            16f, 1.6f, new Color(1.00f, 0.78f, 0.25f, 0.40f)
        );
        AddDropShadow(scoreCard.gameObject, new Color(0f, 0f, 0f, 0.45f), new Vector2(0f, -4f));

        UIShapeGraphic gemBadge = CreateRoundedCard(
            "GemBadgeBg", scoreCard.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(16f, -14f), new Vector2(46f, 46f),
            new Color(1.00f, 0.76f, 0.15f, 0.18f), new Color(1.00f, 0.55f, 0.08f, 0.10f),
            12f, 1f, new Color(1.00f, 0.82f, 0.30f, 0.35f)
        );
        CreateVectorIcon("GemIcon", gemBadge.transform, UIShapeGraphic.ShapeType.GemIcon, new Vector2(26f, 26f), new Color(1.00f, 0.82f, 0.20f, 1f));

        CreateStyledText(
            "ScoreCaption", scoreCard.transform, defaultFont, "ĐIỂM SỐ & TINH THỂ",
            11, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.65f, 0.76f, 0.92f, 0.85f),
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(74f, -15f), new Vector2(245f, 18f), false
        );

        Text scoreTxt = CreateStyledText(
            "ScoreText", scoreCard.transform, defaultFont, $"0 ĐIỂM  (0/{totalCrystals})",
            21, FontStyle.Bold, TextAnchor.MiddleLeft, Color.white,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(74f, -34f), new Vector2(248f, 28f), true
        );

        UIShapeGraphic crystalTrack = CreateRoundedCard(
            "CrystalProgressTrack", scoreCard.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(20f, -73f), new Vector2(296f, 10f),
            new Color(1f, 1f, 1f, 0.10f), new Color(1f, 1f, 1f, 0.06f),
            5f, 0f, Color.clear
        );
        UIShapeGraphic crystalFill = CreateRoundedCard(
            "CrystalProgressFill", crystalTrack.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(0f, 10f),
            new Color(1.00f, 0.86f, 0.28f, 1f), new Color(1.00f, 0.58f, 0.10f, 1f),
            5f, 0f, Color.clear
        );

        // 2. Thẻ HUD Khiên Bảo Vệ (Ngay bên dưới Thẻ Điểm)
        UIShapeGraphic shieldCard = CreateRoundedCard(
            "HUD_ShieldCard", canvasObj.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -126f), new Vector2(336f, 66f),
            new Color(0.07f, 0.11f, 0.21f, 0.82f), new Color(0.05f, 0.08f, 0.15f, 0.88f),
            14f, 1.5f, new Color(0.45f, 0.62f, 0.88f, 0.22f)
        );
        AddDropShadow(shieldCard.gameObject, new Color(0f, 0f, 0f, 0.35f), new Vector2(0f, -3f));

        UIShapeGraphic shieldIcon = CreateVectorIcon("ShieldIcon", shieldCard.transform, UIShapeGraphic.ShapeType.ShieldIcon, new Vector2(24f, 26f), new Color(0.55f, 0.70f, 0.90f, 0.45f));
        RectTransform shieldIconRect = shieldIcon.rectTransform;
        shieldIconRect.anchorMin = new Vector2(0f, 1f);
        shieldIconRect.anchorMax = new Vector2(0f, 1f);
        shieldIconRect.pivot = new Vector2(0.5f, 0.5f);
        shieldIconRect.anchoredPosition = new Vector2(33f, -25f);

        Text shieldTxt = CreateStyledText(
            "ShieldText", shieldCard.transform, defaultFont, "Khiên: Chưa kích hoạt",
            15, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.70f, 0.80f, 0.94f, 0.80f),
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(56f, -12f), new Vector2(264f, 26f), true
        );

        UIShapeGraphic shieldTrack = CreateRoundedCard(
            "ShieldProgressTrack", shieldCard.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(20f, -47f), new Vector2(296f, 7f),
            new Color(1f, 1f, 1f, 0.08f), new Color(1f, 1f, 1f, 0.05f),
            3.5f, 0f, Color.clear
        );
        UIShapeGraphic shieldFill = CreateRoundedCard(
            "ShieldProgressFill", shieldTrack.transform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(0f, 7f),
            new Color(0.35f, 0.95f, 1.00f, 1f), new Color(0.12f, 0.62f, 1.00f, 1f),
            3.5f, 0f, Color.clear
        );

        // 3. Viên nang Đồng hồ Thời gian (Chính giữa phía trên)
        UIShapeGraphic timerPill = CreateRoundedCard(
            "HUD_TimerPill", canvasObj.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -20f), new Vector2(180f, 56f),
            new Color(0.08f, 0.13f, 0.23f, 0.86f), new Color(0.05f, 0.08f, 0.16f, 0.90f),
            28f, 1.5f, new Color(0.05f, 0.88f, 0.80f, 0.34f)
        );
        AddDropShadow(timerPill.gameObject, new Color(0f, 0f, 0f, 0.40f), new Vector2(0f, -4f));

        CreateStyledText(
            "TimerCaption", timerPill.transform, defaultFont, "THỜI GIAN",
            10, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.55f, 0.88f, 0.86f, 0.85f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -7f), new Vector2(150f, 15f), false
        );
        Text timerTxt = CreateStyledText(
            "TimerText", timerPill.transform, defaultFont, "00:00",
            21, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -23f), new Vector2(150f, 26f), true
        );

        // 4. Thẻ Mạng sống (3 Icon Trái tim Vector) & Nút Tạm dừng Góc Trên Phải
        UIShapeGraphic livesCard = CreateRoundedCard(
            "HUD_LivesCard", canvasObj.transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-88f, -20f), new Vector2(226f, 56f),
            new Color(0.08f, 0.12f, 0.22f, 0.86f), new Color(0.05f, 0.08f, 0.15f, 0.92f),
            16f, 1.5f, new Color(1.00f, 0.35f, 0.45f, 0.35f)
        );
        AddDropShadow(livesCard.gameObject, new Color(0f, 0f, 0f, 0.40f), new Vector2(0f, -4f));

        Text livesTxt = CreateStyledText(
            "LivesText", livesCard.transform, defaultFont, "Mạng: 3",
            16, FontStyle.Bold, TextAnchor.MiddleLeft, Color.white,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(95f, 32f), true
        );

        Graphic[] hearts = new Graphic[3];
        for (int i = 0; i < 3; i++)
        {
            UIShapeGraphic heart = CreateVectorIcon($"HeartIcon_{i + 1}", livesCard.transform, UIShapeGraphic.ShapeType.HeartIcon, new Vector2(26f, 26f), new Color(1.00f, 0.30f, 0.42f, 1f));
            RectTransform hr = heart.rectTransform;
            hr.anchorMin = new Vector2(1f, 0.5f);
            hr.anchorMax = new Vector2(1f, 0.5f);
            hr.pivot = new Vector2(0.5f, 0.5f);
            hr.anchoredPosition = new Vector2(-94f + i * 33f, 0f);
            hearts[i] = heart;
        }

        // Nút Tạm dừng (Pause)
        Button pauseBtn = CreateModernButton(
            "PauseButton", canvasObj.transform, defaultFont, "❚❚", 17,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), new Vector2(54f, 56f),
            16f,
            new Color(0.11f, 0.17f, 0.29f, 0.90f), new Color(0.07f, 0.11f, 0.20f, 0.94f),
            new Color(0.55f, 0.75f, 1.00f, 0.35f),
            out Text pauseBtnLabel
        );

        // 5. Thanh thông báo nổi Toast (Dưới Đồng hồ Thời gian)
        UIShapeGraphic toastCard = CreateRoundedCard(
            "HUD_ToastBanner", canvasObj.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -86f), new Vector2(420f, 38f),
            new Color(0.08f, 0.13f, 0.24f, 0.92f), new Color(0.05f, 0.08f, 0.16f, 0.95f),
            19f, 1.5f, new Color(0.05f, 0.90f, 0.80f, 0.65f)
        );
        toastCard.raycastTarget = false;
        CanvasGroup toastCg = toastCard.gameObject.AddComponent<CanvasGroup>();
        toastCg.interactable = false;
        toastCg.blocksRaycasts = false;
        toastCg.alpha = 0f;

        Text toastTxt = CreateStyledText(
            "ToastText", toastCard.transform, defaultFont, "",
            14, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(390f, 32f), true
        );
        toastTxt.raycastTarget = false;

        // 6. Cần gạt cảm ứng Vòng tròn Neon (Virtual Joystick) góc dưới bên trái
        BuildNeonVirtualJoystick(canvasObj.transform);

        // 7. Thanh gợi ý điều khiển tinh gọn góc dưới bên phải
        UIShapeGraphic hintPill = CreateRoundedCard(
            "HUD_ControlsHint", canvasObj.transform,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-24f, 22f), new Vector2(396f, 38f),
            new Color(0.06f, 0.10f, 0.19f, 0.62f), new Color(0.04f, 0.07f, 0.14f, 0.70f),
            19f, 1f, new Color(0.65f, 0.80f, 1.00f, 0.18f)
        );
        hintPill.raycastTarget = false;
        Text hintTxt = CreateStyledText(
            "HintText", hintPill.transform, defaultFont, "WASD / Phím mũi tên  hoặc  Cần gạt cảm ứng  •  ESC: Tạm dừng",
            12, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.75f, 0.84f, 0.96f, 0.82f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(376f, 30f), false
        );
        hintTxt.raycastTarget = false;

        // 8. Bảng Kết quả & Tạm dừng (Modal có Backdrop mờ & Thẻ thống kê chi tiết)
        GameObject panelObj = new GameObject("ResultPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        Image backdropImg = panelObj.AddComponent<Image>();
        backdropImg.color = new Color(0.02f, 0.04f, 0.09f, 0.78f);
        StretchFullScreen(panelObj.GetComponent<RectTransform>());
        CanvasGroup modalCg = panelObj.AddComponent<CanvasGroup>();

        UIShapeGraphic modalCard = CreateRoundedCard(
            "ResultCard", panelObj.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(530f, 384f),
            new Color(0.09f, 0.14f, 0.25f, 0.97f), new Color(0.05f, 0.08f, 0.16f, 0.99f),
            24f, 2.2f, new Color(0.18f, 0.95f, 0.55f, 0.80f)
        );
        AddDropShadow(modalCard.gameObject, new Color(0f, 0f, 0f, 0.65f), new Vector2(0f, -10f));

        // Huy hiệu tròn trên đỉnh Modal
        UIShapeGraphic badgeBg = new GameObject("ResultBadgeBg").AddComponent<UIShapeGraphic>();
        badgeBg.transform.SetParent(modalCard.transform, false);
        badgeBg.shapeType = UIShapeGraphic.ShapeType.Circle;
        badgeBg.color = new Color(0.18f, 0.95f, 0.55f, 0.18f);
        badgeBg.borderThickness = 2f;
        badgeBg.borderColor = new Color(0.18f, 0.95f, 0.55f, 0.75f);
        RectTransform badgeRect = badgeBg.rectTransform;
        badgeRect.anchorMin = new Vector2(0.5f, 0.5f);
        badgeRect.anchorMax = new Vector2(0.5f, 0.5f);
        badgeRect.pivot = new Vector2(0.5f, 0.5f);
        badgeRect.anchoredPosition = new Vector2(0f, 124f);
        badgeRect.sizeDelta = new Vector2(72f, 72f);

        UIShapeGraphic badgeIcon = CreateVectorIcon("ResultBadgeIcon", badgeBg.transform, UIShapeGraphic.ShapeType.StarIcon, new Vector2(36f, 36f), new Color(0.18f, 0.95f, 0.55f, 1f));

        Text resultTitle = CreateStyledText(
            "ResultTitleText", modalCard.transform, defaultFont, "CHIẾN THẮNG!",
            34, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.18f, 0.95f, 0.55f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 58f), new Vector2(470f, 46f), true
        );

        Text resultSubtitle = CreateStyledText(
            "ResultSubtitleText", modalCard.transform, defaultFont, "Xuất sắc! Bạn đã thu thập toàn bộ Tinh thể Năng lượng.",
            15, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.74f, 0.83f, 0.95f, 0.92f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 18f), new Vector2(460f, 40f), false
        );
        resultSubtitle.horizontalOverflow = HorizontalWrapMode.Wrap;
        resultSubtitle.verticalOverflow = VerticalWrapMode.Overflow;

        // Hàng 3 ô Thống kê kết quả (Điểm - Tinh thể - Thời gian)
        Text statScoreVal    = CreateStatMiniBox("StatBox_Score",    modalCard.transform, defaultFont, "TỔNG ĐIỂM", "0",     new Vector2(-152f, -48f), new Color(1.00f, 0.82f, 0.25f, 1f));
        Text statCrystalsVal = CreateStatMiniBox("StatBox_Crystals", modalCard.transform, defaultFont, "TINH THỂ",  $"0/{totalCrystals}", new Vector2(0f, -48f),    new Color(0.15f, 0.92f, 0.85f, 1f));
        Text statTimeVal     = CreateStatMiniBox("StatBox_Time",     modalCard.transform, defaultFont, "THỜI GIAN", "00:00", new Vector2(152f, -48f),  Color.white);

        // Cụm nút hành động tự căn giữa bằng HorizontalLayoutGroup
        GameObject btnRowObj = new GameObject("ModalActionButtons");
        btnRowObj.transform.SetParent(modalCard.transform, false);
        RectTransform btnRowRect = btnRowObj.AddComponent<RectTransform>();
        btnRowRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRowRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRowRect.pivot = new Vector2(0.5f, 0.5f);
        btnRowRect.anchoredPosition = new Vector2(0f, -134f);
        btnRowRect.sizeDelta = new Vector2(460f, 56f);

        HorizontalLayoutGroup hlg = btnRowObj.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 18f;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        Button resumeBtn = CreateModernButton(
            "ResumeButton", btnRowObj.transform, defaultFont, "TIẾP TỤC", 18,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(195f, 50f),
            25f,
            new Color(0.06f, 0.78f, 0.68f, 1f), new Color(0.04f, 0.55f, 0.52f, 1f),
            new Color(0.50f, 1.00f, 0.92f, 0.65f),
            out _
        );
        resumeBtn.gameObject.SetActive(false);

        Button restartBtn = CreateModernButton(
            "RestartButton", btnRowObj.transform, defaultFont, "CHƠI LẠI", 18,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(205f, 50f),
            25f,
            new Color(0.16f, 0.64f, 1.00f, 1f), new Color(0.09f, 0.42f, 0.85f, 1f),
            new Color(0.60f, 0.88f, 1.00f, 0.70f),
            out _
        );

        panelObj.SetActive(false);

        // 9. Kết nối toàn bộ tham chiếu vào GameManager
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.totalPickups = totalCrystals;
        gm.scoreText = scoreTxt;
        gm.livesText = livesTxt;
        gm.shieldText = shieldTxt;
        gm.timerText = timerTxt;

        gm.scoreCardRect = scoreCard.rectTransform;
        gm.livesCardRect = livesCard.rectTransform;
        gm.crystalProgressFill = crystalFill.rectTransform;
        gm.crystalBarMaxWidth = 296f;

        gm.shieldCardBackground = shieldCard;
        gm.shieldIconGraphic = shieldIcon;
        gm.shieldProgressFill = shieldFill.rectTransform;
        gm.shieldBarMaxWidth = 296f;
        gm.heartIcons = hearts;

        gm.pauseButton = pauseBtn;
        gm.pauseButtonLabel = pauseBtnLabel;
        gm.resumeButton = resumeBtn;

        gm.resultPanel = panelObj;
        gm.resultCanvasGroup = modalCg;
        gm.resultCardRect = modalCard.rectTransform;
        gm.resultCardGraphic = modalCard;
        gm.resultBadgeBg = badgeBg;
        gm.resultBadgeIcon = badgeIcon;
        gm.resultTitleText = resultTitle;
        gm.resultSubtitleText = resultSubtitle;
        gm.statScoreValueText = statScoreVal;
        gm.statCrystalsValueText = statCrystalsVal;
        gm.statTimeValueText = statTimeVal;
        gm.restartButton = restartBtn;

        gm.toastCanvasGroup = toastCg;
        gm.toastRect = toastCard.rectTransform;
        gm.toastBackground = toastCard;
        gm.toastText = toastTxt;
        gm.screenFlashOverlay = flashImg;
    }

    private static void BuildNeonVirtualJoystick(Transform canvasTransform)
    {
        GameObject joyBgObj = new GameObject("Mobile_VirtualJoystick");
        joyBgObj.transform.SetParent(canvasTransform, false);

        UIShapeGraphic joyBasePad = joyBgObj.AddComponent<UIShapeGraphic>();
        joyBasePad.shapeType = UIShapeGraphic.ShapeType.Circle;
        joyBasePad.useGradient = true;
        joyBasePad.color = new Color(0.08f, 0.14f, 0.25f, 0.56f);
        joyBasePad.bottomColor = new Color(0.04f, 0.07f, 0.14f, 0.68f);

        RectTransform joyBgRect = joyBgObj.GetComponent<RectTransform>();
        joyBgRect.anchorMin = new Vector2(0f, 0f);
        joyBgRect.anchorMax = new Vector2(0f, 0f);
        joyBgRect.pivot = new Vector2(0.5f, 0.5f);
        joyBgRect.anchoredPosition = new Vector2(142f, 142f);
        joyBgRect.sizeDelta = new Vector2(178f, 178f);

        // Vòng sáng Neon bao ngoài
        UIShapeGraphic outerRing = new GameObject("JoystickOuterRing").AddComponent<UIShapeGraphic>();
        outerRing.transform.SetParent(joyBgObj.transform, false);
        outerRing.shapeType = UIShapeGraphic.ShapeType.Ring;
        outerRing.borderThickness = 3.2f;
        outerRing.color = new Color(0.0f, 0.90f, 0.80f, 0.34f);
        outerRing.raycastTarget = false;
        StretchFullScreen(outerRing.rectTransform);

        // Vòng tròn chia tâm bên trong
        UIShapeGraphic innerGuide = new GameObject("JoystickInnerGuide").AddComponent<UIShapeGraphic>();
        innerGuide.transform.SetParent(joyBgObj.transform, false);
        innerGuide.shapeType = UIShapeGraphic.ShapeType.Ring;
        innerGuide.borderThickness = 1.4f;
        innerGuide.color = new Color(1f, 1f, 1f, 0.10f);
        innerGuide.raycastTarget = false;
        RectTransform innerRect = innerGuide.rectTransform;
        innerRect.anchorMin = new Vector2(0.5f, 0.5f);
        innerRect.anchorMax = new Vector2(0.5f, 0.5f);
        innerRect.pivot = new Vector2(0.5f, 0.5f);
        innerRect.anchoredPosition = Vector2.zero;
        innerRect.sizeDelta = new Vector2(96f, 96f);

        // 4 Đèn chấm chỉ hướng (Trên, Dưới, Trái, Phải)
        Vector2[] dotPositions = {
            new Vector2(0f, 68f),
            new Vector2(0f, -68f),
            new Vector2(-68f, 0f),
            new Vector2(68f, 0f)
        };
        Graphic[] dirDots = new Graphic[4];
        for (int i = 0; i < 4; i++)
        {
            UIShapeGraphic dot = new GameObject($"DirDot_{i}").AddComponent<UIShapeGraphic>();
            dot.transform.SetParent(joyBgObj.transform, false);
            dot.shapeType = UIShapeGraphic.ShapeType.Circle;
            dot.color = new Color(0.75f, 0.88f, 1.0f, 0.22f);
            dot.raycastTarget = false;
            RectTransform dr = dot.rectTransform;
            dr.anchorMin = new Vector2(0.5f, 0.5f);
            dr.anchorMax = new Vector2(0.5f, 0.5f);
            dr.pivot = new Vector2(0.5f, 0.5f);
            dr.anchoredPosition = dotPositions[i];
            dr.sizeDelta = new Vector2(9f, 9f);
            dirDots[i] = dot;
        }

        // Núm gạt tròn Neon phát sáng ở tâm
        GameObject joyHandleObj = new GameObject("JoystickHandle");
        joyHandleObj.transform.SetParent(joyBgObj.transform, false);
        UIShapeGraphic joyHandleShape = joyHandleObj.AddComponent<UIShapeGraphic>();
        joyHandleShape.shapeType = UIShapeGraphic.ShapeType.Circle;
        joyHandleShape.useGradient = true;
        joyHandleShape.color = new Color(0.12f, 0.96f, 0.84f, 0.94f);
        joyHandleShape.bottomColor = new Color(0.00f, 0.62f, 0.78f, 0.94f);
        joyHandleShape.borderThickness = 2.5f;
        joyHandleShape.borderColor = new Color(0.80f, 1.00f, 0.96f, 0.88f);
        joyHandleShape.raycastTarget = false;
        AddDropShadow(joyHandleObj, new Color(0f, 0f, 0f, 0.45f), new Vector2(0f, -3f));

        RectTransform joyHandleRect = joyHandleObj.GetComponent<RectTransform>();
        joyHandleRect.anchorMin = new Vector2(0.5f, 0.5f);
        joyHandleRect.anchorMax = new Vector2(0.5f, 0.5f);
        joyHandleRect.pivot = new Vector2(0.5f, 0.5f);
        joyHandleRect.anchoredPosition = Vector2.zero;
        joyHandleRect.sizeDelta = new Vector2(72f, 72f);

        // Điểm phản quang tâm núm gạt
        UIShapeGraphic handleCore = new GameObject("HandleCoreHighlight").AddComponent<UIShapeGraphic>();
        handleCore.transform.SetParent(joyHandleObj.transform, false);
        handleCore.shapeType = UIShapeGraphic.ShapeType.Circle;
        handleCore.color = new Color(1f, 1f, 1f, 0.28f);
        handleCore.raycastTarget = false;
        RectTransform coreRect = handleCore.rectTransform;
        coreRect.anchorMin = new Vector2(0.5f, 0.5f);
        coreRect.anchorMax = new Vector2(0.5f, 0.5f);
        coreRect.pivot = new Vector2(0.5f, 0.5f);
        coreRect.anchoredPosition = new Vector2(0f, 6f);
        coreRect.sizeDelta = new Vector2(28f, 20f);

        VirtualJoystick vJoy = joyBgObj.AddComponent<VirtualJoystick>();
        vJoy.backgroundRect = joyBgRect;
        vJoy.handleRect = joyHandleRect;
        vJoy.outerRingGraphic = outerRing;
        vJoy.handleGraphic = joyHandleShape;
        vJoy.directionDots = dirDots;
        vJoy.handleRange = 56f;
    }

    // =========================================================================
    // CÁC HÀM TIỆN ÍCH DỰNG THÀNH PHẦN UI BO GÓC & ICON VECTOR
    // =========================================================================

    private static UIShapeGraphic CreateRoundedCard(
        string name, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPos, Vector2 size,
        Color topColor, Color bottomColor,
        float radius, float borderThickness, Color borderColor)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        UIShapeGraphic shape = obj.AddComponent<UIShapeGraphic>();
        shape.shapeType = UIShapeGraphic.ShapeType.RoundedRect;
        shape.color = topColor;
        shape.useGradient = true;
        shape.bottomColor = bottomColor;
        shape.cornerRadius = radius;
        shape.borderThickness = borderThickness;
        shape.borderColor = borderColor;

        RectTransform rect = shape.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;
        return shape;
    }

    private static UIShapeGraphic CreateVectorIcon(string name, Transform parent, UIShapeGraphic.ShapeType iconType, Vector2 size, Color iconColor)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        UIShapeGraphic icon = obj.AddComponent<UIShapeGraphic>();
        icon.shapeType = iconType;
        icon.color = iconColor;
        icon.raycastTarget = false;

        RectTransform rect = icon.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        return icon;
    }

    private static Text CreateStyledText(
        string name, Transform parent, Font font, string content,
        int fontSize, FontStyle style, TextAnchor alignment, Color color,
        Vector2 anchor, Vector2 pivot, Vector2 anchoredPos, Vector2 size, bool withShadow)
    {
        GameObject txtObj = new GameObject(name);
        txtObj.transform.SetParent(parent, false);

        Text txt = txtObj.AddComponent<Text>();
        txt.font = font;
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.alignment = alignment;
        txt.color = color;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;

        if (withShadow)
        {
            AddDropShadow(txtObj, new Color(0f, 0f, 0f, 0.65f), new Vector2(0f, -1.5f));
        }

        RectTransform rect = txtObj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;
        return txt;
    }

    private static Button CreateModernButton(
        string name, Transform parent, Font font, string label, int fontSize,
        Vector2 anchor, Vector2 pivot, Vector2 anchoredPos, Vector2 size,
        float radius, Color topCol, Color bottomCol, Color borderCol,
        out Text labelText)
    {
        UIShapeGraphic bg = CreateRoundedCard(
            name, parent, anchor, anchor, pivot, anchoredPos, size,
            topCol, bottomCol, radius, 1.8f, borderCol
        );
        AddDropShadow(bg.gameObject, new Color(0f, 0f, 0f, 0.45f), new Vector2(0f, -4f));

        Button btn = bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        cb.pressedColor = new Color(0.82f, 0.86f, 0.94f, 1f);
        cb.selectedColor = Color.white;
        cb.fadeDuration = 0.08f;
        btn.colors = cb;

        labelText = CreateStyledText(
            "ButtonLabel", bg.transform, font, label,
            fontSize, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size, true
        );
        labelText.raycastTarget = false;
        return btn;
    }

    private static Text CreateStatMiniBox(string name, Transform parent, Font font, string caption, string defaultValue, Vector2 pos, Color valueColor)
    {
        UIShapeGraphic box = CreateRoundedCard(
            name, parent,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            pos, new Vector2(140f, 68f),
            new Color(1f, 1f, 1f, 0.06f), new Color(1f, 1f, 1f, 0.03f),
            14f, 1f, new Color(1f, 1f, 1f, 0.12f)
        );

        CreateStyledText(
            "Caption", box.transform, font, caption,
            10, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.62f, 0.74f, 0.90f, 0.85f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -9f), new Vector2(128f, 16f), false
        );

        return CreateStyledText(
            "Value", box.transform, font, defaultValue,
            21, FontStyle.Bold, TextAnchor.MiddleCenter, valueColor,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -29f), new Vector2(128f, 28f), true
        );
    }

    private static void AddDropShadow(GameObject target, Color shadowColor, Vector2 distance)
    {
        Shadow shadow = target.AddComponent<Shadow>();
        shadow.effectColor = shadowColor;
        shadow.effectDistance = distance;
    }

    private static void StretchFullScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
#endif
