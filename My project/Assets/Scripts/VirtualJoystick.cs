using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Cần gạt cảm ứng ảo (Virtual Joystick) cho Điện thoại & Chuột máy tính:
/// Đàn hồi mượt mà về tâm khi thả tay, hiển thị gọn gàng trong lúc chơi.
/// </summary>
public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public static VirtualJoystick Instance { get; private set; }

    [Header("Tham chiếu Giao diện Joystick")]
    public RectTransform backgroundRect;
    public RectTransform handleRect;
    public float handleRange = 54f;

    public Vector2 InputVector { get; private set; } = Vector2.zero;
    private bool isDragging = false;

    void Awake()
    {
        Instance = this;
        if (backgroundRect == null)
            backgroundRect = GetComponent<RectTransform>();
    }

    void OnDisable()
    {
        isDragging = false;
        InputVector = Vector2.zero;
        if (handleRect != null)
            handleRect.anchoredPosition = Vector2.zero;
    }

    void Update()
    {
        if (!isDragging && handleRect != null && handleRect.anchoredPosition.sqrMagnitude > 0.1f)
        {
            handleRect.anchoredPosition = Vector2.Lerp(handleRect.anchoredPosition, Vector2.zero, Time.unscaledDeltaTime * 20f);
        }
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
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            Vector2 radius = backgroundRect.sizeDelta * 0.5f;
            if (radius.x <= 0.01f || radius.y <= 0.01f) return;

            InputVector = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
            if (InputVector.magnitude > 1.0f)
            {
                InputVector = InputVector.normalized;
            }

            handleRect.anchoredPosition = InputVector * handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        InputVector = Vector2.zero;
    }
}
