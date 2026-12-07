public static class CreatureCombatRules
{
    public static bool CanTarget(
        CreatureIdentity attacker,
        CreatureIdentity target,
        bool attackerIsDeadly)
    {
        if (attacker == null || target == null)
            return false;

        if (attacker == target)
            return false;

        if (attacker.Faction == Faction.Player)
        {
            return target.Faction == Faction.Wild;
        }

        if (attacker.Faction == Faction.Wild)
        {
            if (attacker.Faction != target.Faction)
                return true;

            if (attackerIsDeadly)
                return true;

            return attacker.Species != target.Species;
        }

        return false;
    }

    public static bool CanDamage(
        CreatureIdentity attacker,
        CreatureIdentity target,
        bool attackerIsDeadly)
    {
        return CanTarget(attacker, target, attackerIsDeadly);
    }
}
