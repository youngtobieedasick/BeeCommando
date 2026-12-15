/// <summary>
/// Đối tượng có thể nhận sát thương. IsPlayerSide = true cho người chơi,
/// false cho quái. Đạn chỉ gây sát thương cho phe đối lập.
/// </summary>
public interface IDamageable
{
    bool IsPlayerSide { get; }
    void TakeDamage(int damage);
}
