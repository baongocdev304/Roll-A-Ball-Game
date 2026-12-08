using UnityEngine;

/// <summary>
/// Điều khiển Camera góc nhìn thứ 3 bám theo Quả cầu (Player) mượt mà
/// với khoảng cách (offset) ổn định mà không bị xoay lộn vòng theo bóng.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Mục tiêu cần bám theo (Quả cầu Player)")]
    public Transform target;

    [Header("Khoảng cách cố định từ Camera tới Player")]
    public Vector3 offset = new Vector3(0f, 10.5f, -10.5f);

    [Header("Độ mượt bám theo (Lerp)")]
    public float smoothSpeed = 12f;

    void Start()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));

        Vector3 lookDir = target.position - transform.position;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
        }
    }
}
