using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float lifetime = 2.5f;

    int damage;
    bool fromPlayer;

    public void Init(Vector2 direction, float speed, int dmg, bool isPlayerBullet)
    {
        damage = dmg;
        fromPlayer = isPlayerBullet;
        GetComponent<Rigidbody2D>().velocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Ground>() != null)
        {
            Destroy(gameObject);
            return;
        }

        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target == null || target.IsPlayerSide == fromPlayer) return;

        target.TakeDamage(damage);
        Destroy(gameObject);
    }
}
