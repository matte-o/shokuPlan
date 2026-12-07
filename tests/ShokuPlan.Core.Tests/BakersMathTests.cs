namespace ShokuPlan.Core.Tests;

public class BakersMathTests
{
    // [Theory] + [InlineData] runs the same test once per row of data.
    [Theory]
    [InlineData(10, 500, 2.0)]    // salt
    [InlineData(40, 500, 8.0)]    // sugar
    [InlineData(500, 500, 100.0)] // flour itself is always 100%
    [InlineData(0, 500, 0.0)]     // ingredient not used
    [InlineData(7, 300, 2.3)]     // 2.333… rounds to 2.3
    public void Percent_ReturnsIngredientAsPercentOfFlour(decimal ingredient, decimal flour, decimal expected)
    {
        var result = BakersMath.Percent(ingredient, flour);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Hydration_ReturnsLiquidAsPercentOfFlour()
    {
        var result = BakersMath.Hydration(liquidGrams: 340, flourGrams: 500);

        Assert.Equal(68.0m, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Percent_Throws_WhenFlourIsZeroOrNegative(decimal flour)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BakersMath.Percent(10, flour));
    }

    [Fact]
    public void Percent_Throws_WhenIngredientIsNegative()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BakersMath.Percent(-1, 500));
    }
}
