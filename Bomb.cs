using UnityEngine;

/// <summary>Bom do ong bomber thả xuống. Nổ khi chạm đất hoặc người chơi.</summary>
public class Bomb : MonoBehaviour
{
    public float radius = 2f;
    public int damage = 1;
    public Sprite explosionSprite;   // hình vụ nổ (rộng 1 đơn vị, sẽ phóng theo bán kính)

    bool exploded;

    void Start()
    {
        Destroy(gameObject, 6f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded) return;
        if (other.GetComponent<Ground>() != null || other.GetComponentInParent<PlayerController>() != null)
            Explode();
    }

    void Explode()
    {
        exploded = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D h in hits)
        {
            PlayerController pl = h.GetComponentInParent<PlayerController>();
            if (pl != null) pl.TakeDamage(damage);
        }

        // Hiệu ứng nổ đơn giản: một hình tròn cam mờ dần
        SpriteRenderer own = GetComponent<SpriteRenderer>();
        Sprite fxSprite = explosionSprite != null ? explosionSprite : (own != null ? own.sprite : null);
        if (fxSprite != null)
        {
            GameObject fx = new GameObject("Explosion");
            SpriteRenderer sr = fx.AddComponent<SpriteRenderer>();
            sr.sprite = fxSprite;
            sr.color = explosionSprite != null ? Color.white : new Color(1f, 0.55f, 0.1f, 0.75f);
            sr.sortingOrder = 7;
            fx.transform.position = transform.position;
            fx.transform.localScale = Vector3.one * radius * 2f;
            Destroy(fx, 0.15f);
        }

        Destroy(gameObject);
    }
}
