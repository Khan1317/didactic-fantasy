using RpgGame.Domain.Common;

namespace RpgGame.Domain.Tests.Common;

public class HealthTests
{
    [Fact]
    public void Constructor_WithValidCurrentAndMax_ExposesBothValues()
    {
        var health = new Health(current: 12, max: 30);

        Assert.Equal(12, health.Current);
        Assert.Equal(30, health.Max);
    }

    [Fact]
    public void Full_CreatesHealthWithCurrentEqualToMax()
    {
        var health = Health.Full(30);

        Assert.Equal(30, health.Current);
        Assert.Equal(30, health.Max);
    }

    [Fact]
    public void Constructor_WithZeroCurrent_IsAllowed()
    {
        var health = new Health(current: 0, max: 30);

        Assert.Equal(0, health.Current);
        Assert.Equal(30, health.Max);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithNonPositiveMax_ThrowsArgumentOutOfRangeException(int invalidMax)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Health(current: 0, max: invalidMax));

        Assert.Equal("max", exception.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithNegativeCurrent_ThrowsArgumentOutOfRangeException(int invalidCurrent)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Health(current: invalidCurrent, max: 30));

        Assert.Equal("current", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithCurrentGreaterThanMax_ThrowsArgumentOutOfRangeException()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Health(current: 31, max: 30));

        Assert.Equal("current", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Full_WithNonPositiveMax_ThrowsArgumentOutOfRangeException(int invalidMax)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Health.Full(invalidMax));
    }

    [Fact]
    public void TakeDamage_WithAmountLessThanCurrent_ReducesCurrentAndKeepsMax()
    {
        var health = Health.Full(30);

        var damaged = health.TakeDamage(12);

        Assert.Equal(18, damaged.Current);
        Assert.Equal(30, damaged.Max);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(25)]
    [InlineData(1_000)]
    [InlineData(int.MaxValue)]
    public void TakeDamage_WithAmountEqualToOrGreaterThanCurrent_ClampsCurrentToZero(int amount)
    {
        var health = new Health(current: 10, max: 30);

        var damaged = health.TakeDamage(amount);

        Assert.Equal(0, damaged.Current);
        Assert.Equal(30, damaged.Max);
    }

    [Fact]
    public void TakeDamage_WhenCurrentIsAlreadyZero_StaysAtZero()
    {
        var health = new Health(current: 0, max: 30);

        var damaged = health.TakeDamage(5);

        Assert.Equal(0, damaged.Current);
        Assert.Equal(30, damaged.Max);
    }

    [Fact]
    public void TakeDamage_WithZeroAmount_ReturnsEqualHealth()
    {
        var health = new Health(current: 10, max: 30);

        var damaged = health.TakeDamage(0);

        Assert.Equal(health, damaged);
    }

    [Fact]
    public void TakeDamage_DoesNotMutateOriginalHealth()
    {
        var original = Health.Full(30);

        var damaged = original.TakeDamage(12);

        Assert.Equal(30, original.Current);
        Assert.Equal(18, damaged.Current);
    }

    [Fact]
    public void TakeDamage_WithNegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        var health = Health.Full(30);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => health.TakeDamage(-1));

        Assert.Equal("amount", exception.ParamName);
    }

    [Fact]
    public void Heal_WithAmountLessThanMissingHealth_IncreasesCurrentAndKeepsMax()
    {
        var health = new Health(current: 10, max: 30);

        var healed = health.Heal(15);

        Assert.Equal(25, healed.Current);
        Assert.Equal(30, healed.Max);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(99)]
    [InlineData(1_000)]
    [InlineData(int.MaxValue)]
    public void Heal_WithAmountEqualToOrGreaterThanMissingHealth_ClampsCurrentToMax(int amount)
    {
        var health = new Health(current: 10, max: 30);

        var healed = health.Heal(amount);

        Assert.Equal(30, healed.Current);
        Assert.Equal(30, healed.Max);
    }

    [Fact]
    public void Heal_WhenCurrentIsAlreadyMax_StaysAtMax()
    {
        var health = Health.Full(30);

        var healed = health.Heal(5);

        Assert.Equal(30, healed.Current);
        Assert.Equal(30, healed.Max);
    }

    [Fact]
    public void Heal_WithZeroAmount_ReturnsEqualHealth()
    {
        var health = new Health(current: 10, max: 30);

        var healed = health.Heal(0);

        Assert.Equal(health, healed);
    }

    [Fact]
    public void Heal_DoesNotMutateOriginalHealth()
    {
        var original = new Health(current: 10, max: 30);

        var healed = original.Heal(5);

        Assert.Equal(10, original.Current);
        Assert.Equal(15, healed.Current);
    }

    [Fact]
    public void Heal_WithNegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        var health = Health.Full(30);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => health.Heal(-1));

        Assert.Equal("amount", exception.ParamName);
    }

    [Fact]
    public void Equality_WithSameValues_ReturnsTrue()
    {
        var first = new Health(current: 12, max: 30);
        var second = new Health(current: 12, max: 30);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_WithDifferentValues_ReturnsFalse()
    {
        var first = new Health(current: 12, max: 30);
        var second = new Health(current: 13, max: 30);

        Assert.NotEqual(first, second);
    }
}
