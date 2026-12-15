using UnityEngine;

/// <summary>Đom đóm: bay lượn nhẹ và nhấp nháy.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Firefly : MonoBehaviour
{
    Vector3 center;
    float phase;
    SpriteRenderer sr;
    Color baseColor;

    void Start()
    {
        center = transform.localPosition;
        phase = Random.value * 10f;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        float t = Time.time + phase;
        transform.localPosition = center + new Vector3(Mathf.Sin(t * 0.7f) * 0.6f, Mathf.Sin(t * 1.1f) * 0.4f, 0f);
        Color c = baseColor;
        c.a = baseColor.a * (0.5f + 0.5f * Mathf.Sin(t * 2.5f));
        sr.color = c;
    }
}
