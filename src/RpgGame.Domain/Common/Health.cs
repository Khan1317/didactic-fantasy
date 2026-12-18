namespace RpgGame.Domain.Common;

/// <summary>
/// Salud de un combatiente. Es un objeto de valor inmutable con dos invariantes:
/// la salud máxima es mayor que cero y la actual está entre 0 y la máxima.
/// </summary>
public sealed record Health
{
    /// <summary>Salud actual. Nunca es negativa ni supera <see cref="Max"/>.</summary>
    public int Current { get; }

    /// <summary>Salud máxima. Siempre es mayor que cero.</summary>
    public int Max { get; }

    /// <summary>
    /// Crea una salud con los valores indicados.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Si <paramref name="max"/> no es mayor que cero, o si <paramref name="current"/>
    /// es negativa o supera a <paramref name="max"/>.
    /// </exception>
    public Health(int current, int max)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(max);
        ArgumentOutOfRangeException.ThrowIfNegative(current);

        if (current > max)
        {
            throw new ArgumentOutOfRangeException(
                nameof(current),
                current,
                "La salud actual no puede superar la salud máxima.");
        }

        Current = current;
        Max = max;
    }

    /// <summary>Crea una salud llena: la salud actual es igual a la máxima.</summary>
    public static Health Full(int max) => new(max, max);

    /// <summary>
    /// Devuelve una salud nueva tras recibir daño. La salud actual nunca baja de cero:
    /// si el daño iguala o supera la salud restante, el resultado queda en cero.
    /// </summary>
    /// <param name="amount">Cantidad de daño. Debe ser cero o positiva.</param>
    /// <returns>Una nueva instancia de <see cref="Health"/> con el daño aplicado.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="amount"/> es negativo.</exception>
    public Health TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return new Health(Math.Max(0, Current - amount), Max);
    }

    /// <summary>
    /// Devuelve una salud nueva tras curarse. La salud actual nunca supera la máxima:
    /// si la curación excede lo que falta, el resultado queda en <see cref="Max"/>.
    /// </summary>
    /// <param name="amount">Cantidad curada. Debe ser cero o positiva.</param>
    /// <returns>Una nueva instancia de <see cref="Health"/> con la curación aplicada.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="amount"/> es negativo.</exception>
    public Health Heal(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        // Sumamos en long para que una cantidad enorme (p. ej. int.MaxValue) no desborde el int.
        var healedCurrent = (int)Math.Min(Max, Current + (long)amount);
        return new Health(healedCurrent, Max);
    }
}
