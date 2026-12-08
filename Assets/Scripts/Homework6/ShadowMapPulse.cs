using UnityEngine;

/// <summary>Animates a decorative beacon without changing collision geometry.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public sealed class ShadowMapPulse : MonoBehaviour
{
    [SerializeField] private float frequency = 2f;
    [SerializeField] private float minimumAlpha = 0.45f;
    private SpriteRenderer visual;
    private Color baseColor;

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        baseColor = visual.color;
    }

    private void Update()
    {
        float blend = (Mathf.Sin(Time.time * frequency) + 1f) * 0.5f;
        Color color = baseColor;
        color.a = Mathf.Lerp(minimumAlpha, baseColor.a, blend);
        visual.color = color;
    }
}
