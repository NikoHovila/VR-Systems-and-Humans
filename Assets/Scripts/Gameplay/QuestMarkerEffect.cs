using UnityEngine;

public class QuestMarkerEffect : MonoBehaviour
{
    [Header("Spinning")]
    [SerializeField] private Vector3 spinAxis = Vector3.up;
    [SerializeField] private float spinSpeedDegreesPerSecond = 45f;

    private void Update()
    {
        float deltaTime = Time.unscaledDeltaTime;

        if (spinAxis.sqrMagnitude > 0f && spinSpeedDegreesPerSecond != 0f)
            transform.Rotate(spinAxis.normalized, spinSpeedDegreesPerSecond * deltaTime, Space.Self);
    }
}
