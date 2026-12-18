using RpgGame.Domain.Common;
using RpgGame.Domain.Combat;

namespace RpgGame.Domain.Tests.Combat;

public class DamageCalculatorTests
{
    [Fact]
    public void CalculatePhysicalDamage_WhenStrengthExceedsDefense_ReturnsDifference()
    {
        var attacker = new StatBlock(strength: 10, defense: 3, magic: 50, magicDefense: 40, speed: 20);
        var defender = new StatBlock(strength: 8, defense: 4, magic: 2, magicDefense: 5, speed: 9);

        var damage = DamageCalculator.CalculatePhysicalDamage(attacker, defender);

        Assert.Equal(6, damage);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(10, 11)]
    [InlineData(10, 100)]
    public void CalculatePhysicalDamage_WhenDefenseMatchesOrExceedsStrength_ReturnsMinimumDamage(
        int strength, int defense)
    {
        var attacker = new StatBlock(strength, 0, 0, 0, 0);
        var defender = new StatBlock(0, defense, 0, 0, 0);

        var damage = DamageCalculator.CalculatePhysicalDamage(attacker, defender);

        Assert.Equal(DamageCalculator.MinimumDamage, damage);
    }

    [Fact]
    public void CalculateMagicalDamage_WhenMagicExceedsMagicDefense_ReturnsDifference()
    {
        var attacker = new StatBlock(strength: 10, defense: 3, magic: 50, magicDefense: 40, speed: 20);
        var defender = new StatBlock(strength: 8, defense: 4, magic: 2, magicDefense: 5, speed: 9);

        var damage = DamageCalculator.CalculateMagicalDamage(attacker, defender);

        Assert.Equal(45, damage);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(10, 11)]
    [InlineData(10, 100)]
    public void CalculateMagicalDamage_WhenMagicDefenseMatchesOrExceedsMagic_ReturnsMinimumDamage(
        int magic, int magicDefense)
    {
        var attacker = new StatBlock(0, 0, magic, 0, 0);
        var defender = new StatBlock(0, 0, 0, magicDefense, 0);

        var damage = DamageCalculator.CalculateMagicalDamage(attacker, defender);

        Assert.Equal(DamageCalculator.MinimumDamage, damage);
    }

    [Fact]
    public void CalculatePhysicalDamage_WithNullAttacker_ThrowsArgumentNullException()
    {
        var defender = new StatBlock(1, 1, 1, 1, 1);

        var exception = Assert.Throws<ArgumentNullException>(
            () => DamageCalculator.CalculatePhysicalDamage(null!, defender));

        Assert.Equal("attacker", exception.ParamName);
    }

    [Fact]
    public void CalculatePhysicalDamage_WithNullDefender_ThrowsArgumentNullException()
    {
        var attacker = new StatBlock(1, 1, 1, 1, 1);

        var exception = Assert.Throws<ArgumentNullException>(
            () => DamageCalculator.CalculatePhysicalDamage(attacker, null!));

        Assert.Equal("defender", exception.ParamName);
    }

    [Fact]
    public void CalculateMagicalDamage_WithNullAttacker_ThrowsArgumentNullException()
    {
        var defender = new StatBlock(1, 1, 1, 1, 1);

        var exception = Assert.Throws<ArgumentNullException>(
            () => DamageCalculator.CalculateMagicalDamage(null!, defender));

        Assert.Equal("attacker", exception.ParamName);
    }

    [Fact]
    public void CalculateMagicalDamage_WithNullDefender_ThrowsArgumentNullException()
    {
        var attacker = new StatBlock(1, 1, 1, 1, 1);

        var exception = Assert.Throws<ArgumentNullException>(
            () => DamageCalculator.CalculateMagicalDamage(attacker, null!));

        Assert.Equal("defender", exception.ParamName);
    }
}
