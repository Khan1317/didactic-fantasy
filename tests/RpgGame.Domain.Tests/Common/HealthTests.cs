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
