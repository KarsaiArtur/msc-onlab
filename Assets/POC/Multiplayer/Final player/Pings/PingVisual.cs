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

    [Header("Selector")]
    [SerializeField] private Sprite selectorSprite;
    public Sprite SelectorSprite => selectorSprite;

    public PingType Type => type;

    [Header("Ring")]
    [ColorUsage(true, true)]
    [SerializeField] private Color ringColor = Color.white;

    public Color RingColor => ringColor;

    [Header("Movement")]
    [SerializeField] private float amplitude = 0.015f;
    [SerializeField] private float moveDuration = 1.2f;
    [SerializeField] private float pauseDuration = 0.25f;

    [Header("Ring Animation")]
    [SerializeField] private float minRingScale = 0.9f;
    [SerializeField] private float maxRingScale = 1.1f;
    public float RingScale { get; private set; } = 1f;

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

        float safeMoveDuration = Mathf.Max(0.0001f, moveDuration);
        float cycleDuration = safeMoveDuration * 2f + pauseDuration * 2f;
        float cycleTime = elapsedTime % cycleDuration;

        float animationProgress;

        // Pause at the bottom
        if (cycleTime < pauseDuration)
        {
            animationProgress = 0f;
        }
        // Move upwards
        else if (cycleTime < pauseDuration + safeMoveDuration)
        {
            float t = (cycleTime - pauseDuration) / safeMoveDuration;

            animationProgress = Mathf.SmoothStep(0f, 1f, t);
        }
        // Pause at the top
        else if (cycleTime < pauseDuration * 2f + safeMoveDuration)
        {
            animationProgress = 1f;
        }
        // Move downwards
        else
        {
            float t =
                (cycleTime - pauseDuration * 2f - safeMoveDuration)
                / safeMoveDuration;

            animationProgress = 1f - Mathf.SmoothStep(0f, 1f, t);
        }

        float offset = Mathf.Lerp(
            -amplitude,
            amplitude,
            animationProgress
        );

        transform.localPosition = new Vector3(
            startLocalPosition.x,
            startLocalPosition.y + offset,
            startLocalPosition.z
        );

        // A ring mérete az ikon mozgását követi.
        RingScale = Mathf.Lerp(
            minRingScale,
            maxRingScale,
            animationProgress
        );
    }
}