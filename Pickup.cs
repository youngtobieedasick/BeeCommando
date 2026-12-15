using UnityEngine;

public enum PickupKind { Rapid, Spread, Health, Life }

public class Pickup : MonoBehaviour
{
    public PickupKind kind = PickupKind.Rapid;
    public float lifetime = 12f;

    Vector3 start;

    void Start()
    {
        start = transform.position;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position = start + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.15f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController p = other.GetComponentInParent<PlayerController>();
        if (p == null || p.Health <= 0) return;

        switch (kind)
        {
            case PickupKind.Rapid:  p.GiveWeapon(WeaponType.Rapid);  break;
            case PickupKind.Spread: p.GiveWeapon(WeaponType.Spread); break;
            case PickupKind.Health: p.Heal(1); break;
            case PickupKind.Life:   GameManager.Instance.AddLife(); break;
        }

        GameManager.Instance.AddScore(50);
        Destroy(gameObject);
    }
}
