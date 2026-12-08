using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Quản lý điểm số, số mạng, trạng thái Khiên, bộ đếm thời gian, Tạm dừng
/// cùng hệ thống giao diện HUD hiện đại (thanh tiến độ, tim mạng sống, thông báo nổi, hiệu ứng Modal).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Cấu hình Trò chơi")]
    public int totalPickups = 10;
    public int currentPickups = 0;
    public int score = 0;
    public int lives = 3;
    public int maxLives = 3;
    public float shieldMaxDuration = 5.0f;
    public bool isGameOver = false;
    public bool isPaused = false;

    [Header("Giao diện UI Cơ bản")]
    public Text scoreText;
    public Text livesText;
    public Text shieldText;
    public Text timerText;
    public GameObject resultPanel;
    public Text resultTitleText;
    public Button restartButton;

    [Header("Giao diện HUD Nâng cao (Thanh tiến độ & Icon)")]
    public RectTransform scoreCardRect;
    public RectTransform livesCardRect;
    public RectTransform crystalProgressFill;
    public float crystalBarMaxWidth = 296f;

    public UIShapeGraphic shieldCardBackground;
    public Graphic shieldIconGraphic;
    public RectTransform shieldProgressFill;
    public float shieldBarMaxWidth = 296f;

    public Graphic[] heartIcons;

    [Header("Nút Tạm dừng & Tiếp tục")]
    public Button pauseButton;
    public Text pauseButtonLabel;
    public Button resumeButton;

    [Header("Hiệu ứng Bảng Kết quả (Modal)")]
    public CanvasGroup resultCanvasGroup;
    public RectTransform resultCardRect;
    public UIShapeGraphic resultCardGraphic;
    public UIShapeGraphic resultBadgeBg;
    public UIShapeGraphic resultBadgeIcon;
    public Text resultSubtitleText;
    public Text statScoreValueText;
    public Text statCrystalsValueText;
    public Text statTimeValueText;

    [Header("Thông báo Nổi (Toast) & Nháy Màn hình")]
    public CanvasGroup toastCanvasGroup;
    public RectTransform toastRect;
    public UIShapeGraphic toastBackground;
    public Text toastText;
    public Graphic screenFlashOverlay;

    // Biến trạng thái nội bộ cho hiệu ứng chuyển động UI mượt
    private float elapsedSeconds = 0f;
    private bool currentShieldActive = false;
    private float currentShieldRemaining = 0f;

    private float targetCrystalProgress = 0f;
    private float displayedCrystalProgress = 0f;

    private float modalAnimProgress = 1f;
    private float toastHoldTimer = 0f;
    private Vector2 toastBasePos = new Vector2(0f, -86f);
    private Color currentFlashColor = Color.clear;

    // Màu chủ đạo giao diện
    private static readonly Color ActiveHeartColor   = new Color(1.00f, 0.30f, 0.42f, 1.00f);
    private static readonly Color InactiveHeartColor = new Color(0.55f, 0.65f, 0.80f, 0.16f);
    private static readonly Color ShieldIdleBorder   = new Color(0.45f, 0.62f, 0.88f, 0.22f);
    private static readonly Color ShieldActiveBorder = new Color(0.15f, 0.85f, 1.00f, 0.92f);
    private static readonly Color ShieldIdleIcon     = new Color(0.55f, 0.70f, 0.90f, 0.45f);
    private static readonly Color ShieldActiveIcon   = new Color(0.20f, 0.92f, 1.00f, 1.00f);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;
        elapsedSeconds = 0f;
        maxLives = Mathf.Max(maxLives, lives);

        // Tự động đếm tổng số tinh thể Pickup trong màn chơi
        Rotator[] allItems = FindObjectsByType<Rotator>(FindObjectsSortMode.None);
        int count = 0;
        foreach (Rotator item in allItems)
        {
            if (item.itemType == Rotator.ItemType.CrystalPickup && item.gameObject.activeInHierarchy)
            {
                count++;
            }
        }
        if (count > 0)
        {
            totalPickups = count;
        }

        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(TogglePause);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(TogglePause);
        }

        if (toastRect != null)
        {
            toastBasePos = toastRect.anchoredPosition;
        }
        if (toastCanvasGroup != null)
        {
            toastCanvasGroup.alpha = 0f;
        }
        if (screenFlashOverlay != null)
        {
            screenFlashOverlay.color = Color.clear;
        }

        displayedCrystalProgress = 0f;
        targetCrystalProgress = 0f;
        ApplyProgressWidth(crystalProgressFill, 0f, crystalBarMaxWidth);
        ApplyProgressWidth(shieldProgressFill, 0f, shieldBarMaxWidth);

        RefreshHUD();
        ShowToast("Thu thập đủ " + totalPickups + " Tinh thể Năng lượng!", new Color(0.05f, 0.90f, 0.80f, 1f));
    }

    void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;

        // Phím tắt ESC để Tạm dừng / Tiếp tục trên máy tính
        if (!isGameOver && WasPauseKeyPressed())
        {
            TogglePause();
        }

        // Cập nhật đồng hồ thời gian chơi
        if (!isGameOver && !isPaused)
        {
            elapsedSeconds += Time.deltaTime;
            UpdateTimerDisplay();
        }

        AnimateHUDElements(unscaledDt);
        AnimateToast(unscaledDt);
        AnimateScreenFlash(unscaledDt);
        AnimateModal(unscaledDt);
    }

    /// <summary>
    /// Cộng điểm khi người chơi thu thập 1 khối tinh thể năng lượng.
    /// </summary>
    public void CollectPickup(int points = 10)
    {
        if (isGameOver) return;

        score += points;
        currentPickups++;
        targetCrystalProgress = totalPickups > 0 ? Mathf.Clamp01((float)currentPickups / totalPickups) : 1f;

        if (scoreCardRect != null)
        {
            scoreCardRect.localScale = new Vector3(1.08f, 1.08f, 1f);
        }

        RefreshHUD();

        // Kiểm tra điều kiện Chiến thắng
        if (currentPickups >= totalPickups)
        {
            TriggerScreenFlash(new Color(0.20f, 1.00f, 0.60f, 0.28f));
            EndGame(true);
        }
        else
        {
            ShowToast($"+{points} ĐIỂM  •  Tinh thể {currentPickups}/{totalPickups}", new Color(1.00f, 0.78f, 0.18f, 1f));
        }
    }

    /// <summary>
    /// Thông báo hiệu ứng giao diện khi kích hoạt Khiên bảo vệ.
    /// </summary>
    public void NotifyShieldActivated(float duration)
    {
        shieldMaxDuration = Mathf.Max(1f, duration);
        UpdateUI(true, duration);
        TriggerScreenFlash(new Color(0.15f, 0.75f, 1.00f, 0.24f));
        ShowToast("KHIÊN BẢO VỆ BẬT  •  Có thể húc vỡ chướng ngại!", new Color(0.20f, 0.88f, 1.00f, 1f));
    }

    /// <summary>
    /// Thông báo hiệu ứng giao diện khi dùng Khiên húc vỡ chướng ngại vật.
    /// </summary>
    public void NotifyObstacleDestroyed()
    {
        if (isGameOver) return;
        TriggerScreenFlash(new Color(0.20f, 0.90f, 1.00f, 0.20f));
        ShowToast("ĐÃ PHÁ HỦY CHƯỚNG NGẠI VẬT!", new Color(0.25f, 0.95f, 1.00f, 1f));
    }

    /// <summary>
    /// Trừ mạng khi người chơi va chạm chướng ngại vật hoặc rơi khỏi sàn.
    /// </summary>
    public void LoseLife()
    {
        if (isGameOver) return;

        lives--;

        if (livesCardRect != null)
        {
            livesCardRect.localScale = new Vector3(1.12f, 1.12f, 1f);
        }

        TriggerScreenFlash(new Color(1.00f, 0.18f, 0.25f, 0.34f));
        RefreshHUD();

        // Kiểm tra điều kiện Thất bại
        if (lives <= 0)
        {
            EndGame(false);
        }
        else
        {
            ShowToast($"MẤT 1 MẠNG!  •  Còn lại {lives} mạng", new Color(1.00f, 0.35f, 0.42f, 1f));
        }
    }

    /// <summary>
    /// Cập nhật hiển thị Điểm, Mạng và Khiên bảo vệ trên màn hình.
    /// </summary>
    public void UpdateUI(bool shieldActive, float shieldRemainingTime)
    {
        currentShieldActive = shieldActive;
        currentShieldRemaining = Mathf.Max(0f, shieldRemainingTime);
        RefreshHUD();
    }

    private void RefreshHUD()
    {
        if (scoreText != null)
        {
            scoreText.text = $"{score} ĐIỂM  ({currentPickups}/{totalPickups})";
        }

        int clampedLives = Mathf.Max(0, lives);
        if (livesText != null)
        {
            livesText.text = $"Mạng: {clampedLives}";
        }

        // Cập nhật dãy Icon Trái tim
        if (heartIcons != null)
        {
            for (int i = 0; i < heartIcons.Length; i++)
            {
                if (heartIcons[i] == null) continue;
                bool alive = i < clampedLives;
                heartIcons[i].color = alive ? ActiveHeartColor : InactiveHeartColor;
                float s = alive ? 1.0f : 0.82f;
                heartIcons[i].rectTransform.localScale = new Vector3(s, s, 1f);
            }
        }

        // Cập nhật thẻ trạng thái Khiên bảo vệ & thanh đếm ngược
        if (shieldText != null)
        {
            if (currentShieldActive)
            {
                shieldText.text = $"KHIÊN BẢO VỆ: {currentShieldRemaining:F1}s";
                shieldText.color = new Color(0.35f, 0.95f, 1f, 1f);
            }
            else
            {
                shieldText.text = "Khiên: Chưa kích hoạt";
                shieldText.color = new Color(0.70f, 0.80f, 0.94f, 0.78f);
            }
        }

        if (shieldCardBackground != null)
        {
            shieldCardBackground.borderColor = currentShieldActive ? ShieldActiveBorder : ShieldIdleBorder;
            shieldCardBackground.SetVerticesDirty();
        }

        if (shieldIconGraphic != null)
        {
            if (currentShieldActive)
            {
                // Nhấp nháy cảnh báo nhanh khi khiên sắp hết (< 1.5 giây)
                float pulse = currentShieldRemaining < 1.5f
                    ? 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 18f)
                    : 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * 6f);
                Color c = ShieldActiveIcon;
                c.a = pulse;
                shieldIconGraphic.color = c;
            }
            else
            {
                shieldIconGraphic.color = ShieldIdleIcon;
            }
        }

        float shieldRatio = (currentShieldActive && shieldMaxDuration > 0.01f)
            ? Mathf.Clamp01(currentShieldRemaining / shieldMaxDuration)
            : 0f;
        ApplyProgressWidth(shieldProgressFill, shieldRatio, shieldBarMaxWidth);

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;
        int totalSec = Mathf.FloorToInt(elapsedSeconds);
        int mins = totalSec / 60;
        int secs = totalSec % 60;
        timerText.text = $"{mins:00}:{secs:00}";
    }

    /// <summary>
    /// Bật / Tắt chế độ Tạm dừng màn chơi.
    /// </summary>
    public void TogglePause()
    {
        if (isGameOver) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseButtonLabel != null)
        {
            pauseButtonLabel.text = isPaused ? "▶" : "❚❚";
        }

        if (isPaused)
        {
            OpenModal(
                title: "TẠM DỪNG",
                subtitle: "Trò chơi đang tạm dừng. Bấm Tiếp tục để lăn bóng!",
                accentColor: new Color(0.05f, 0.88f, 0.82f, 1f),
                badgeShape: UIShapeGraphic.ShapeType.GemIcon,
                showResume: true
            );
        }
        else
        {
            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Kết thúc màn chơi (Thắng hoặc Thua).
    /// </summary>
    private void EndGame(bool isWin)
    {
        isGameOver = true;
        isPaused = false;
        Time.timeScale = 0f;

        if (isWin)
        {
            OpenModal(
                title: "CHIẾN THẮNG!",
                subtitle: "Xuất sắc! Bạn đã thu thập toàn bộ Tinh thể Năng lượng.",
                accentColor: new Color(0.18f, 0.95f, 0.55f, 1f),
                badgeShape: UIShapeGraphic.ShapeType.StarIcon,
                showResume: false
            );
        }
        else
        {
            OpenModal(
                title: "THẤT BẠI",
                subtitle: "Quả cầu đã hết mạng! Hãy né chướng ngại hoặc nhặt Khiên xanh.",
                accentColor: new Color(1.00f, 0.32f, 0.40f, 1f),
                badgeShape: UIShapeGraphic.ShapeType.HeartIcon,
                showResume: false
            );
        }
    }

    private void OpenModal(string title, string subtitle, Color accentColor, UIShapeGraphic.ShapeType badgeShape, bool showResume)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }

        modalAnimProgress = 0f;
        if (resultCanvasGroup != null) resultCanvasGroup.alpha = 0f;
        if (resultCardRect != null) resultCardRect.localScale = new Vector3(0.82f, 0.82f, 1f);

        if (resultTitleText != null)
        {
            resultTitleText.text = title;
            resultTitleText.color = accentColor;
        }

        if (resultSubtitleText != null)
        {
            resultSubtitleText.text = subtitle;
        }

        if (resultCardGraphic != null)
        {
            Color borderCol = accentColor;
            borderCol.a = 0.78f;
            resultCardGraphic.borderColor = borderCol;
            resultCardGraphic.SetVerticesDirty();
        }

        if (resultBadgeBg != null)
        {
            Color bg = accentColor;
            bg.a = 0.18f;
            resultBadgeBg.color = bg;
            Color ring = accentColor;
            ring.a = 0.70f;
            resultBadgeBg.borderColor = ring;
            resultBadgeBg.SetVerticesDirty();
        }

        if (resultBadgeIcon != null)
        {
            resultBadgeIcon.shapeType = badgeShape;
            resultBadgeIcon.color = accentColor;
            resultBadgeIcon.SetVerticesDirty();
        }

        if (statScoreValueText != null)
        {
            statScoreValueText.text = score.ToString();
        }

        if (statCrystalsValueText != null)
        {
            statCrystalsValueText.text = $"{currentPickups}/{totalPickups}";
        }

        if (statTimeValueText != null)
        {
            int totalSec = Mathf.FloorToInt(elapsedSeconds);
            statTimeValueText.text = $"{(totalSec / 60):00}:{(totalSec % 60):00}";
        }

        if (resumeButton != null)
        {
            resumeButton.gameObject.SetActive(showResume);
        }
    }

    /// <summary>
    /// Hiển thị thanh thông báo nổi ngắn gọn phía trên màn hình.
    /// </summary>
    public void ShowToast(string message, Color accentColor)
    {
        if (toastText == null || toastCanvasGroup == null) return;

        toastText.text = message;
        toastHoldTimer = 1.65f;
        toastCanvasGroup.alpha = 1f;

        if (toastBackground != null)
        {
            Color border = accentColor;
            border.a = 0.72f;
            toastBackground.borderColor = border;
            toastBackground.SetVerticesDirty();
        }

        if (toastRect != null)
        {
            toastRect.anchoredPosition = toastBasePos + new Vector2(0f, 14f);
            toastRect.localScale = new Vector3(0.94f, 0.94f, 1f);
        }
    }

    /// <summary>
    /// Nháy nhẹ lớp phủ màu toàn màn hình khi va chạm hoặc kích hoạt kỹ năng.
    /// </summary>
    public void TriggerScreenFlash(Color flashColor)
    {
        if (screenFlashOverlay == null) return;
        currentFlashColor = flashColor;
        screenFlashOverlay.color = currentFlashColor;
    }

    private void AnimateHUDElements(float dt)
    {
        // Làm mượt thanh tiến độ Tinh thể
        if (Mathf.Abs(displayedCrystalProgress - targetCrystalProgress) > 0.0005f)
        {
            displayedCrystalProgress = Mathf.Lerp(displayedCrystalProgress, targetCrystalProgress, dt * 10f);
            ApplyProgressWidth(crystalProgressFill, displayedCrystalProgress, crystalBarMaxWidth);
        }

        // Trả kích thước nảy (punch scale) của các thẻ HUD về 1.0
        if (scoreCardRect != null && (scoreCardRect.localScale - Vector3.one).sqrMagnitude > 0.0001f)
        {
            scoreCardRect.localScale = Vector3.Lerp(scoreCardRect.localScale, Vector3.one, dt * 14f);
        }

        if (livesCardRect != null && (livesCardRect.localScale - Vector3.one).sqrMagnitude > 0.0001f)
        {
            livesCardRect.localScale = Vector3.Lerp(livesCardRect.localScale, Vector3.one, dt * 14f);
        }
    }

    private void AnimateToast(float dt)
    {
        if (toastCanvasGroup == null || toastCanvasGroup.alpha <= 0.001f) return;

        if (toastRect != null)
        {
            toastRect.anchoredPosition = Vector2.Lerp(toastRect.anchoredPosition, toastBasePos, dt * 14f);
            toastRect.localScale = Vector3.Lerp(toastRect.localScale, Vector3.one, dt * 14f);
        }

        if (toastHoldTimer > 0f)
        {
            toastHoldTimer -= dt;
        }
        else
        {
            toastCanvasGroup.alpha = Mathf.MoveTowards(toastCanvasGroup.alpha, 0f, dt * 2.8f);
        }
    }

    private void AnimateScreenFlash(float dt)
    {
        if (screenFlashOverlay == null || currentFlashColor.a <= 0.002f) return;

        currentFlashColor.a = Mathf.MoveTowards(currentFlashColor.a, 0f, dt * 1.15f);
        screenFlashOverlay.color = currentFlashColor;
    }

    private void AnimateModal(float dt)
    {
        if (resultPanel == null || !resultPanel.activeSelf || modalAnimProgress >= 1f) return;

        modalAnimProgress = Mathf.MoveTowards(modalAnimProgress, 1f, dt * 4.2f);
        float t = modalAnimProgress;

        // Đường cong Ease-Out Back tạo độ nảy nhẹ sang trọng khi mở bảng Kết quả
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        float tm1 = t - 1f;
        float easeOutBack = 1f + c3 * tm1 * tm1 * tm1 + c1 * tm1 * tm1;

        if (resultCanvasGroup != null)
        {
            resultCanvasGroup.alpha = Mathf.Clamp01(t * 1.35f);
        }

        if (resultCardRect != null)
        {
            float scale = Mathf.LerpUnclamped(0.82f, 1.0f, easeOutBack);
            resultCardRect.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private static void ApplyProgressWidth(RectTransform fillRect, float normalizedRatio, float maxWidth)
    {
        if (fillRect == null) return;
        float width = Mathf.Clamp01(normalizedRatio) * maxWidth;
        fillRect.sizeDelta = new Vector2(width, fillRect.sizeDelta.y);
    }

    private static bool WasPauseKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }

    /// <summary>
    /// Tải lại màn chơi hiện tại khi bấm nút Chơi lại.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
