using RpgGame.Domain.Common;

namespace RpgGame.Domain.Tests.Common;

public class StatBlockTests
{
    [Fact]
    public void Constructor_WithValidValues_ExposesAllAttributes()
    {
        var stats = new StatBlock(strength: 12, defense: 7, magic: 9, magicDefense: 5, speed: 8);

        Assert.Equal(12, stats.Strength);
        Assert.Equal(7, stats.Defense);
        Assert.Equal(9, stats.Magic);
        Assert.Equal(5, stats.MagicDefense);
        Assert.Equal(8, stats.Speed);
    }

    [Fact]
    public void Constructor_WithAllZeroes_IsAllowed()
    {
        var stats = new StatBlock(0, 0, 0, 0, 0);

        Assert.Equal(0, stats.Strength);
        Assert.Equal(0, stats.Defense);
        Assert.Equal(0, stats.Magic);
        Assert.Equal(0, stats.MagicDefense);
        Assert.Equal(0, stats.Speed);
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, 0, "strength")]
    [InlineData(0, -1, 0, 0, 0, "defense")]
    [InlineData(0, 0, -1, 0, 0, "magic")]
    [InlineData(0, 0, 0, -1, 0, "magicDefense")]
    [InlineData(0, 0, 0, 0, -1, "speed")]
    public void Constructor_WithNegativeAttribute_ThrowsArgumentOutOfRangeException(
        int strength, int defense, int magic, int magicDefense, int speed, string expectedParamName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new StatBlock(strength, defense, magic, magicDefense, speed));

        Assert.Equal(expectedParamName, exception.ParamName);
    }

    [Fact]
    public void Equality_WithSameValues_ReturnsTrue()
    {
        var first = new StatBlock(10, 5, 8, 4, 6);
        var second = new StatBlock(10, 5, 8, 4, 6);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_WithDifferentValues_ReturnsFalse()
    {
        var first = new StatBlock(10, 5, 8, 4, 6);
        var second = new StatBlock(11, 5, 8, 4, 6);

        Assert.NotEqual(first, second);
    }
}
