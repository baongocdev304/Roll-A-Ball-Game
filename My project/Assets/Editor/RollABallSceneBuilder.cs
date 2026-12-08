#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Công cụ tự động dựng màn chơi Lăn Bóng 3D chân thực + Giao diện phong cách Flappy Bird:
/// - Menu: Tools -> Build Roll-A-Ball Game
/// - Kèm tiện ích tặng Xu thử nghiệm Shop hoặc xóa dữ liệu lưu thử nghiệm.
/// </summary>
public class RollABallSceneBuilder : EditorWindow
{
    [MenuItem("Tools/Build Roll-A-Ball Game", false, 1)]
    public static void BuildCompleteScene()
    {
        CleanupSceneObjects();
        RealisticMaterialFactory.ClearCacheIfInvalid();

        // 1. Tạo Quả bóng Player với vật lý thực tế
        GameObject playerObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        playerObj.name = "Player";
        playerObj.transform.position = new Vector3(0f, 0.5f, 0f);

        Rigidbody rb = playerObj.AddComponent<Rigidbody>();
        rb.mass = 1.0f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
#if UNITY_6000_0_OR_NEWER
        rb.linearDamping = 0.48f;
        rb.angularDamping = 0.42f;
#else
        rb.drag = 0.48f;
        rb.angularDrag = 0.42f;
#endif

        PlayerController playerCtrl = playerObj.AddComponent<PlayerController>();
        playerCtrl.spawnPoint = new Vector3(0f, 0.5f, 0f);

        // 2. Thiết lập Camera góc nhìn thứ 3
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
        }
        mainCam.transform.position = new Vector3(0f, 10.5f, -10.2f);
        mainCam.transform.LookAt(playerObj.transform.position);

        CameraController camCtrl = mainCam.GetComponent<CameraController>();
        if (camCtrl == null) camCtrl = mainCam.gameObject.AddComponent<CameraController>();
        camCtrl.target = playerObj.transform;
        camCtrl.offset = new Vector3(0f, 10.5f, -10.2f);

        // 3. Dựng Đấu trường 3D chân thực (Tường gạch nung, ống trụ xanh, mặt cỏ, đồng xu vàng, vật phẩm)
        ArenaMapType selectedMap = GameDataCatalog.GetSelectedMap();
        GameDifficulty selectedDiff = GameDataCatalog.GetSelectedDifficulty();
        ArenaBuilder.RebuildArena(selectedMap, selectedDiff, playerCtrl);

        // 4. Dựng Giao diện phong cách Flappy Bird & GameManager
        FlappyArcadeUIBuilder.BuildCompleteUI();

        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.totalPickups = GameDataCatalog.GetDifficultyConfig(selectedDiff).pickupCount;

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("✅ Đã dựng xong màn chơi Lăn Bóng 3D chân thực (giao diện mẫu Flappy Bird, 5 Bản đồ, Shop Bóng & Bảng xếp hạng)! Hãy bấm PLAY (▶).");

        EditorUtility.DisplayDialog(
            "Hoàn tất dựng Game Lăn Bóng 3D (Mẫu Flappy Bird)!",
            "Đã tạo thành công:\n" +
            "• Quả bóng & Tường gạch/đá có vân chất liệu 3D chân thực\n" +
            "• Menu Chính: Chơi ngay, Độ khó (Dễ / Thường / Khó)\n" +
            "• Chọn 5 Bản đồ: Đồng cỏ ống xanh, Băng trơn, Hố lửa, Bẫy gai, Sa mạc\n" +
            "• Ăn Ngọc & Đồng xu vàng nhận Xu mua 8 loại Bóng trong Shop\n" +
            "• Bảng xếp hạng & Huy chương lưu điểm trực tiếp trên máy!\n\n" +
            "Hãy bấm nút PLAY (▶) để trải nghiệm ngay!",
            "Chơi ngay");
    }

    [MenuItem("Tools/Tặng +200 Xu (Test Shop Bóng)", false, 20)]
    public static void GrantTestCoins()
    {
        GameDataCatalog.AddCoins(200);
        Debug.Log("🪙 Đã cộng thêm +200 Xu vào ví! Tổng Xu hiện tại: " + GameDataCatalog.GetCoins());
    }

    [MenuItem("Tools/Xóa Dữ Liệu Lưu (Reset Xu, Shop & BXH)", false, 21)]
    public static void ResetAllSavedData()
    {
        if (EditorUtility.DisplayDialog("Xác nhận xóa dữ liệu?",
            "Bạn có muốn đặt lại toàn bộ Xu, các loại Bóng đã mua và Bảng xếp hạng về ban đầu không?",
            "Đặt lại", "Hủy"))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("🔄 Đã đặt lại toàn bộ dữ liệu Xu, Shop bóng và Bảng xếp hạng.");
        }
    }

    private static void CleanupSceneObjects()
    {
        string[] names =
        {
            "RollABall_Environment",
            "Player",
            "Pickups_Container",
            "Obstacles_Container",
            "GameManager",
            "GameCanvas",
            "EventSystem"
        };

        foreach (string n in names)
        {
            GameObject found = GameObject.Find(n);
            while (found != null)
            {
                DestroyImmediate(found);
                found = GameObject.Find(n);
            }
        }
    }
}
#endif
