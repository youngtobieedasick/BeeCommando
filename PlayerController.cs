using UnityEngine;

public enum WeaponType { Normal, Rapid, Spread }

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour, IDamageable
{
    public static PlayerController Instance { get; private set; }

    [Header("Di chuyển")]
    public float moveSpeed = 6f;
    public float jumpSpeed = 13f;
    public float crouchSpeedMultiplier = 0.5f;   // tốc độ khi ngồi
    public float crouchHeight = 0.6f;            // chiều cao khi ngồi (so với lúc đứng)

    [Header("Chiến đấu")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 14f;
    public int maxHealth = 3;
    public float respawnInvulnerable = 2f;
    public WeaponType weapon = WeaponType.Normal;
    public int weaponLevel = 1;
    public const int MaxLevel = 3;

    public int Health { get; private set; }
    public bool IsPlayerSide { get { return true; } }

    // Trạng thái cho PlayerVisual đọc để chọn hình
    public int Facing { get; private set; }
    public float MoveInput { get; private set; }
    public bool Grounded { get; private set; }
    public bool AimingUp { get; private set; }
    public bool IsCrouching { get { return crouching; } }

    static readonly Vector2 StandSize = new Vector2(0.8f, 1.6f);

    Rigidbody2D rb;
    BoxCollider2D col;
    SpriteRenderer[] rends;
    bool crouching;
    float nextFire;
    float invulnUntil;

    void Awake()
    {
        Instance = this;
        Facing = 1;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        rends = GetComponentsInChildren<SpriteRenderer>();
        Health = maxHealth;

        col.size = StandSize;
        col.offset = Vector2.zero;
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        // Không ma sát để không bị dính tường
        col.sharedMaterial = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        bool playing = gm != null && gm.IsPlaying;

        if (!playing)
        {
            if (Health > 0) SetVisible(true);
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        UpdateBlink();

        if (transform.position.y < -12f)
        {
            Die();
            return;
        }

        float h = (GameInput.Right ? 1f : 0f) - (GameInput.Left ? 1f : 0f);
        Grounded = IsGrounded();

        // Giữ S: ngồi xuống, vẫn đi được (chậm hơn) để nhặt vật phẩm
        SetCrouch(Grounded && GameInput.Down);

        MoveInput = h;
        AimingUp = GameInput.Up && !crouching;

        float speed = moveSpeed * (crouching ? crouchSpeedMultiplier : 1f);
        rb.velocity = new Vector2(h * speed, rb.velocity.y);

        if (h != 0f) Facing = h > 0f ? 1 : -1;

        if (Grounded && !crouching && GameInput.JumpDown)
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);

        if (GameInput.Fire && Time.time >= nextFire)
            Fire(h);
    }

    /// <summary>Ngồi / đứng dậy: thu nhỏ vùng va chạm, giữ nguyên chân trên mặt đất.</summary>
    void SetCrouch(bool want)
    {
        if (want == crouching) return;

        if (want)
        {
            crouching = true;
            float hgt = StandSize.y * crouchHeight;
            col.size = new Vector2(StandSize.x, hgt);
            col.offset = new Vector2(0f, -(StandSize.y - hgt) * 0.5f);
        }
        else
        {
            float delta = StandSize.y - col.size.y;
            Bounds b = col.bounds;
            // Chỉ đứng dậy khi phía trên đầu không bị bục chắn
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                new Vector2(b.center.x, b.max.y + delta * 0.5f),
                new Vector2(b.size.x * 0.9f, delta * 0.9f), 0f);
            foreach (Collider2D c in hits)
                if (c.GetComponent<Ground>() != null) return;

            crouching = false;
            col.size = StandSize;
            col.offset = Vector2.zero;
        }
    }

    bool IsGrounded()
    {
        if (rb.velocity.y > 0.1f) return false;
        Bounds b = col.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            new Vector2(b.center.x, b.min.y - 0.05f),
            new Vector2(b.size.x * 0.9f, 0.1f), 0f);
        foreach (Collider2D c in hits)
            if (c.GetComponent<Ground>() != null) return true;
        return false;
    }

    // ---------------------------------------------------------------- Bắn
    void Fire(float h)
    {
        Vector2 dir;
        Vector2 off;   // vị trí nòng súng so với tâm người chơi (khớp với hình vẽ)

        if (AimingUp && Mathf.Abs(h) > 0.01f)
        {
            dir = new Vector2(Facing, 1f).normalized;
            off = new Vector2(0.44f * Facing, 0.53f);
        }
        else if (AimingUp)
        {
            dir = Vector2.up;
            off = new Vector2(0.05f * Facing, 0.71f);
        }
        else
        {
            dir = new Vector2(Facing, 0f);
            off = new Vector2(0.60f * Facing, crouching ? -0.15f : 0.12f);
        }

        Vector2 origin = (Vector2)transform.position + off;
        float cooldown;

        switch (weapon)
        {
            case WeaponType.Rapid:
                cooldown = 0.1f;
                Shoot(origin, dir, weaponLevel >= 3 ? 2 : 1);
                break;

            case WeaponType.Spread:
                cooldown = 0.35f;
                int pellets = 1 + 2 * weaponLevel;   // 3 / 5 / 7 viên
                float total = 40f;
                for (int i = 0; i < pellets; i++)
                {
                    float angle = -total * 0.5f + total * i / (pellets - 1);
                    Vector2 d = Quaternion.Euler(0f, 0f, angle) * dir;
                    Shoot(origin, d, 1);
                }
                break;

            default:
                cooldown = 0.25f;
                Shoot(origin, dir, weaponLevel);     // sát thương = cấp súng
                break;
        }

        nextFire = Time.time + cooldown / (1f + 0.15f * (weaponLevel - 1));
    }

    void Shoot(Vector2 origin, Vector2 dir, int damage)
    {
        if (bulletPrefab == null) return;
        GameObject go = Instantiate(bulletPrefab, origin, Quaternion.identity);
        go.GetComponent<Bullet>().Init(dir, bulletSpeed, damage, true);
    }

    // ------------------------------------------------------ Nhận sát thương
    public void TakeDamage(int damage)
    {
        if (Health <= 0) return;
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;
        if (Time.time < invulnUntil) return;

        Health -= damage;
        if (Health <= 0) Die();
        else invulnUntil = Time.time + 1f;
    }

    void Die()
    {
        bool canContinue = GameManager.Instance.LoseLife();
        if (canContinue)
        {
            Respawn();
        }
        else
        {
            Health = 0;
            rb.velocity = Vector2.zero;
            rb.simulated = false;
            SetVisible(false);
        }
    }

    void Respawn()
    {
        Health = maxHealth;
        crouching = false;
        col.size = StandSize;
        col.offset = Vector2.zero;
        weapon = WeaponType.Normal;   // chết thì mất súng (như Contra)
        weaponLevel = 1;
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -23f, 23f);
        p.y = 2f;
        transform.position = p;
        rb.velocity = Vector2.zero;
        invulnUntil = Time.time + respawnInvulnerable;
    }

    void UpdateBlink()
    {
        bool blink = Time.time < invulnUntil && ((int)(Time.time * 12f) % 2 == 0);
        SetVisible(!blink);
    }

    void SetVisible(bool v)
    {
        foreach (SpriteRenderer r in rends) r.enabled = v;
    }

    // ------------------------------------------------------ Vật phẩm
    public void GiveWeapon(WeaponType type)
    {
        if (weapon == type) weaponLevel = Mathf.Min(MaxLevel, weaponLevel + 1);
        else { weapon = type; weaponLevel = 1; }
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(maxHealth, Health + amount);
    }
}
