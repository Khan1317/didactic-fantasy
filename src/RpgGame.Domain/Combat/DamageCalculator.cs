using RpgGame.Domain.Common;

namespace RpgGame.Domain.Combat;

/// <summary>
/// Reglas puras para calcular el daño de un ataque. No conoce personajes, turnos ni azar:
/// solo recibe los atributos y devuelve la cantidad de daño.
/// </summary>
public static class DamageCalculator
{
    /// <summary>Todo ataque hace al menos este daño, aunque la defensa sea mayor que el ataque.</summary>
    public const int MinimumDamage = 1;

    /// <summary>
    /// Daño de un ataque físico: fuerza del atacante menos defensa del defensor,
    /// con un mínimo de <see cref="MinimumDamage"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// Si <paramref name="attacker"/> o <paramref name="defender"/> son null.
    /// </exception>
    public static int CalculatePhysicalDamage(StatBlock attacker, StatBlock defender)
    {
        ArgumentNullException.ThrowIfNull(attacker);
        ArgumentNullException.ThrowIfNull(defender);

        return Math.Max(MinimumDamage, attacker.Strength - defender.Defense);
    }

    /// <summary>
    /// Daño de un ataque mágico: magia del atacante menos defensa mágica del defensor,
    /// con un mínimo de <see cref="MinimumDamage"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// Si <paramref name="attacker"/> o <paramref name="defender"/> son null.
    /// </exception>
    public static int CalculateMagicalDamage(StatBlock attacker, StatBlock defender)
    {
        ArgumentNullException.ThrowIfNull(attacker);
        ArgumentNullException.ThrowIfNull(defender);

        return Math.Max(MinimumDamage, attacker.Magic - defender.MagicDefense);
    }
}
