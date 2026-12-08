using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Cần gạt cảm ứng ảo (Virtual Joystick) giao diện vòng tròn Neon hiện đại:
/// - Phản hồi sáng vòng viền, phóng nhẹ núm gạt và bật đèn báo hướng (Trên / Dưới / Trái / Phải) khi kéo.
/// - Tự động đàn hồi mượt mà về tâm khi thả tay, hỗ trợ tốt Web Điện thoại (Mobile WebGL), Android, iOS và Chuột.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public static VirtualJoystick Instance { get; private set; }

    [Header("Tham chiếu Giao diện Joystick")]
    public RectTransform backgroundRect;
    public RectTransform handleRect;
    public Graphic outerRingGraphic;
    public Graphic handleGraphic;

    [Tooltip("4 đèn chấm chỉ hướng theo thứ tự: Trên (0), Dưới (1), Trái (2), Phải (3)")]
    public Graphic[] directionDots;

    [Header("Biên độ kéo tối đa (pixel)")]
    public float handleRange = 56f;

    [Header("Màu sắc Phản hồi Trạng thái")]
    public Color idleRingColor = new Color(0.0f, 0.90f, 0.80f, 0.32f);
    public Color activeRingColor = new Color(0.15f, 0.98f, 0.90f, 0.90f);
    public Color idleDotColor = new Color(0.75f, 0.88f, 1.0f, 0.22f);
    public Color activeDotColor = new Color(0.10f, 1.0f, 0.88f, 0.95f);

    // Giá trị đầu ra từ -1 đến 1 cho trục Ngang (Horizontal) và Dọc (Vertical)
    public Vector2 InputVector { get; private set; } = Vector2.zero;

    private bool isDragging = false;

    void Awake()
    {
        Instance = this;
        if (backgroundRect == null)
            backgroundRect = GetComponent<RectTransform>();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        // Đàn hồi mượt núm gạt về tâm khi đã thả tay
        if (!isDragging && handleRect != null)
        {
            handleRect.anchoredPosition = Vector2.Lerp(handleRect.anchoredPosition, Vector2.zero, dt * 20f);
            if (handleRect.anchoredPosition.sqrMagnitude < 0.25f)
            {
                handleRect.anchoredPosition = Vector2.zero;
            }
        }

        // Hiệu ứng co giãn núm gạt & đổi độ sáng viền vòng ngoài
        if (handleRect != null)
        {
            float targetScale = isDragging ? 1.12f : 1.0f;
            Vector3 desired = new Vector3(targetScale, targetScale, 1f);
            handleRect.localScale = Vector3.Lerp(handleRect.localScale, desired, dt * 18f);
        }

        if (outerRingGraphic != null)
        {
            Color targetRing = isDragging ? activeRingColor : idleRingColor;
            outerRingGraphic.color = Color.Lerp(outerRingGraphic.color, targetRing, dt * 15f);
        }

        UpdateDirectionIndicators(dt);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (backgroundRect == null || handleRect == null) return;

        isDragging = true;
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint))
        {
            Vector2 radius = backgroundRect.sizeDelta * 0.5f;
            if (radius.x <= 0.01f || radius.y <= 0.01f) return;

            InputVector = new Vector2(
                localPoint.x / radius.x,
                localPoint.y / radius.y
            );

            // Giới hạn độ dài vector trong khoảng [0, 1]
            if (InputVector.magnitude > 1.0f)
            {
                InputVector = InputVector.normalized;
            }

            // Di chuyển núm gạt (handle) theo ngón tay
            handleRect.anchoredPosition = InputVector * handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        InputVector = Vector2.zero;
    }

    private void UpdateDirectionIndicators(float dt)
    {
        if (directionDots == null || directionDots.Length < 4) return;

        float upWeight    = Mathf.Clamp01(InputVector.y);
        float downWeight  = Mathf.Clamp01(-InputVector.y);
        float leftWeight  = Mathf.Clamp01(-InputVector.x);
        float rightWeight = Mathf.Clamp01(InputVector.x);

        float[] weights = { upWeight, downWeight, leftWeight, rightWeight };
        for (int i = 0; i < 4; i++)
        {
            if (directionDots[i] == null) continue;
            Color desired = Color.Lerp(idleDotColor, activeDotColor, weights[i]);
            directionDots[i].color = Color.Lerp(directionDots[i].color, desired, dt * 18f);

            float dotScale = 1.0f + weights[i] * 0.35f;
            directionDots[i].rectTransform.localScale = Vector3.Lerp(
                directionDots[i].rectTransform.localScale,
                new Vector3(dotScale, dotScale, 1f),
                dt * 18f
            );
        }
    }
}
