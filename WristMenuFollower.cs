using UnityEngine;

public class WristMenuFollower : MonoBehaviour
{
    [Header("Assign your left or right XR hand/controller")]
    public Transform handAnchor;

    [Header("Menu position relative to the hand")]
    public Vector3 localPosition = new Vector3(0f, 0.08f, 0.12f);
    public Vector3 localRotation = new Vector3(45f, 0f, 0f);

    [Header("Follow smoothing")]
    [Range(1f, 30f)]
    public float followSpeed = 15f;

    void LateUpdate()
    {
        if (handAnchor == null)
            return;

        Vector3 targetPosition =
            handAnchor.TransformPoint(localPosition);

        Quaternion targetRotation =
            handAnchor.rotation * Quaternion.Euler(localRotation);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * followSpeed
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * followSpeed
        );
    }
}
