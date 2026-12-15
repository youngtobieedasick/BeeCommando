using UnityEngine;

/// <summary>Chọn hình người lính theo trạng thái: đứng, chạy, nhảy, ngồi, ngắm lên.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerVisual : MonoBehaviour
{
    public Sprite idle;
    public Sprite jump;
    public Sprite up;
    public Sprite diag;
    public Sprite crouch;
    public Sprite[] run;
    public float runFps = 12f;

    SpriteRenderer sr;
    PlayerController pc;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        pc = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        if (pc == null) return;

        sr.flipX = pc.Facing < 0;
        bool moving = Mathf.Abs(pc.MoveInput) > 0.01f;

        Sprite s;
        if (pc.IsCrouching) s = crouch;
        else if (pc.AimingUp && moving) s = diag;
        else if (pc.AimingUp) s = up;
        else if (!pc.Grounded) s = jump;
        else if (moving && run != null && run.Length > 0) s = run[(int)(Time.time * runFps) % run.Length];
        else s = idle;

        if (s != null) sr.sprite = s;
    }
}
