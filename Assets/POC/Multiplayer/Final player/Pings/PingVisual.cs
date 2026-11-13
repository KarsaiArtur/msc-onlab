using UnityEngine;

public enum PingType
{
    Marker,
    Attention,
    Completed,
    Danger
}

public class PingVisual : MonoBehaviour
{
    [Header("Ping Type")]
    [SerializeField] private PingType type;

    public PingType Type => type;

    [Header("Movement")]
    [SerializeField] private float amplitude = 0.015f;
    [SerializeField] private float moveDuration = 1.2f;
    [SerializeField] private float pauseDuration = 0.25f;

    private Vector3 startLocalPosition;
    private float elapsedTime;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        UpdateFloatingAnimation();
    }

    private void UpdateFloatingAnimation()
    {
        elapsedTime += Time.deltaTime;

        float cycleDuration = moveDuration * 2f + pauseDuration * 2f;
        float cycleTime = elapsedTime % cycleDuration;

        float offset;

        // 1. Pause at the bottom
        if (cycleTime < pauseDuration)
        {
            offset = -amplitude;
        }
        // 2. Move upwards
        else if (cycleTime < pauseDuration + moveDuration)
        {
            float t = (cycleTime - pauseDuration) / moveDuration;

            offset = Mathf.Lerp(
                -amplitude,
                amplitude,
                Mathf.SmoothStep(0f, 1f, t)
            );
        }
        // 3. Pause at the top
        else if (cycleTime < pauseDuration * 2f + moveDuration)
        {
            offset = amplitude;
        }
        // 4. Move downwards
        else
        {
            float t =
                (cycleTime - pauseDuration * 2f - moveDuration)
                / moveDuration;

            offset = Mathf.Lerp(
                amplitude,
                -amplitude,
                Mathf.SmoothStep(0f, 1f, t)
            );
        }

        transform.localPosition = new Vector3(
            startLocalPosition.x,
            startLocalPosition.y + offset,
            startLocalPosition.z
        );
    }
}