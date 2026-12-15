using System.Collections;
using UnityEngine;

public enum BeeKind { Walker, Shooter, Bomber, Boss }

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBee : MonoBehaviour, IDamageable
{
    public static int AliveCount;

    public BeeKind kind = BeeKind.Walker;
    public int maxHp = 2;
    public float speed = 1.6f;
    public int score = 100;
    public int contactDamage = 1;
    public float fireInterval = 2f;
    public float fireRange = 9f;
    public float groundOffset = 0.8f;   // khoảng cách từ tâm đến chân khi đứng trên đất

    public GameObject bulletPrefab;
    public GameObject bombPrefab;
    public GameObject[] drops;
    [Range(0f, 1f)] public float dropChance = 0.25f;

    public bool IsPlayerSide { get { return false; } }

    float minX, maxX;
    int dir = 1;
    int hp;
    float timer;
    float baseY;
    float phase;
    int attackCount;
    bool dead;
    bool enraged;
    Vector3 baseScale;
    SpriteRenderer[] rends;
    Color[] origColors;

    void Awake()
    {
        hp = maxHp;
        baseY = transform.position.y;
        baseScale = transform.localScale;
        phase = Random.value * 6f;
        dir = Random.value < 0.5f ? -1 : 1;
        rends = GetComponentsInChildren<SpriteRenderer>();
        origColors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++) origColors[i] = rends[i].color;
    }

    void OnEnable()  { AliveCount++; }
    void OnDestroy() { AliveCount--; }

    /// <summary>Đặt vùng di chuyển (điểm đầu - điểm cuối) và độ khó theo đợt.</summary>
    public void Setup(float left, float right, float speedMultiplier, int extraHp)
    {
        minX = left;
        maxX = right;
        speed *= speedMultiplier;
        maxHp += extraHp;
        hp = maxHp;
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (dead || gm == null || !gm.IsPlaying) return;

        PlayerController pl = PlayerController.Instance;
        bool plAlive = pl != null && pl.Health > 0;

        Vector3 p = transform.position;
        bool engaged = kind == BeeKind.Shooter && plAlive &&
                       Mathf.Abs(pl.transform.position.x - p.x) < fireRange;

        if (engaged)
        {
            dir = pl.transform.position.x >= p.x ? 1 : -1;   // đứng lại ngắm bắn
        }
        else
        {
            p.x += dir * speed * Time.deltaTime;
            if (p.x >= maxX) { p.x = maxX; dir = -1; }
            else if (p.x <= minX) { p.x = minX; dir = 1; }
        }

        if (kind == BeeKind.Bomber || kind == BeeKind.Boss)
            p.y = baseY + Mathf.Sin(Time.time * 2f + phase) * 0.6f;

        transform.position = p;
        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * dir, baseScale.y, baseScale.z);

        timer += Time.deltaTime;
        if (timer >= fireInterval && plAlive)
        {
            if (Attack(pl.transform.position, engaged)) timer = 0f;
        }
    }

    bool Attack(Vector3 target, bool engaged)
    {
        Vector3 pos = transform.position;

        switch (kind)
        {
            case BeeKind.Shooter:
                if (!engaged) return false;
                Shoot(target - pos);
                return true;

            case BeeKind.Bomber:
                if (Mathf.Abs(target.x - pos.x) > 2.5f) return false;
                DropBomb();
                return true;

            case BeeKind.Boss:
                attackCount++;
                if (attackCount % 2 == 1)
                {
                    Vector3 d = target - pos;
                    for (int i = -1; i <= 1; i++)
                        Shoot(Quaternion.Euler(0f, 0f, i * 15f) * d);
                }
                else
                {
                    DropBomb();
                }
                return true;
        }
        return false;
    }

    void Shoot(Vector3 direction)
    {
        if (bulletPrefab == null) return;
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        go.GetComponent<Bullet>().Init((Vector2)direction, 6f, 1, false);
    }

    void DropBomb()
    {
        if (bombPrefab == null) return;
        Instantiate(bombPrefab, transform.position + Vector3.down * 0.5f, Quaternion.identity);
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;
        hp -= damage;

        if (hp <= 0) { Die(); return; }

        if (kind == BeeKind.Boss && !enraged && hp <= maxHp / 2)
        {
            enraged = true;               // dưới 50% máu: bắn nhanh hơn, bay nhanh hơn
            fireInterval *= 0.6f;
            speed *= 1.4f;
        }
        StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        foreach (SpriteRenderer r in rends) r.color = new Color(1f, 0.35f, 0.35f);
        yield return new WaitForSeconds(0.06f);
        for (int i = 0; i < rends.Length; i++) rends[i].color = origColors[i];
    }

    void Die()
    {
        dead = true;
        GameManager gm = GameManager.Instance;
        gm.AddScore(score);

        if (kind != BeeKind.Boss && drops != null && drops.Length > 0 && Random.value < dropChance)
        {
            Vector3 pos = new Vector3(transform.position.x, GameManager.GroundTop + 0.6f, 0f);
            Instantiate(drops[Random.Range(0, drops.Length)], pos, Quaternion.identity);
        }

        if (kind == BeeKind.Boss) gm.Win();
        Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (dead) return;
        PlayerController pl = other.GetComponentInParent<PlayerController>();
        if (pl != null) pl.TakeDamage(contactDamage);
    }
}
