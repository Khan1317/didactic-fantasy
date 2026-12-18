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
}
