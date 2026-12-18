namespace RpgGame.Domain.Common;

/// <summary>
/// Atributos base de un personaje o enemigo. Es un objeto de valor inmutable:
/// dos bloques con los mismos valores son equivalentes.
/// </summary>
public sealed record StatBlock
{
    /// <summary>Fuerza: potencia de los ataques físicos.</summary>
    public int Strength { get; }

    /// <summary>Defensa: reduce el daño físico recibido.</summary>
    public int Defense { get; }

    /// <summary>Magia: potencia de los hechizos y habilidades mágicas.</summary>
    public int Magic { get; }

    /// <summary>Defensa mágica: reduce el daño mágico recibido.</summary>
    public int MagicDefense { get; }

    /// <summary>Velocidad: se usará para determinar el orden de los turnos.</summary>
    public int Speed { get; }

    /// <summary>
    /// Crea un bloque de atributos. Todos los atributos deben ser cero o positivos.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Si alguno de los atributos es negativo.
    /// </exception>
    public StatBlock(int strength, int defense, int magic, int magicDefense, int speed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(strength);
        ArgumentOutOfRangeException.ThrowIfNegative(defense);
        ArgumentOutOfRangeException.ThrowIfNegative(magic);
        ArgumentOutOfRangeException.ThrowIfNegative(magicDefense);
        ArgumentOutOfRangeException.ThrowIfNegative(speed);

        Strength = strength;
        Defense = defense;
        Magic = magic;
        MagicDefense = magicDefense;
        Speed = speed;
    }
}
