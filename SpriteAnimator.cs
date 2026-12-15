using UnityEngine;

/// <summary>Phát hoạt ảnh đơn giản bằng cách lần lượt đổi các khung hình.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 8f;

    SpriteRenderer sr;
    float offset;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        offset = Random.value * 10f;   // mỗi con lệch nhịp một chút
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;
        sr.sprite = frames[(int)((Time.time + offset) * fps) % frames.Length];
    }
}
