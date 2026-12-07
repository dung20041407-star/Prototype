public interface ICreatureDamageable
{
    void TakeDamage(
        int damage,
        int stabilityDamage,
        CreatureIdentity attacker
    );
}
