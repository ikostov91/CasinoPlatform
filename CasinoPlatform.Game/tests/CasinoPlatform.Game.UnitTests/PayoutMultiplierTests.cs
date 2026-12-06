using CasinoPlatform.Game.Application.Services;

namespace CasinoPlatform.Game.UnitTests;

public class PayoutMultiplierTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    [InlineData(49)]
    public void GenerateMultiplier_WhenProbabilityIsBelow50_ReturnsZero(int probability)
    {
        var payoutMultiplier = new PayoutMultiplier();

        var multiplier = payoutMultiplier.GenerateMultiplier(probability);

        Assert.Equal(0m, multiplier);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(70)]
    [InlineData(89)]
    public void GenerateMultiplier_WhenProbabilityIsSmallWin_ReturnsMultiplierBetween1_01And2_00(int probability)
    {
        var payoutMultiplier = new PayoutMultiplier();

        for (var i = 0; i < 100; i++)
        {
            var multiplier = payoutMultiplier.GenerateMultiplier(probability);

            Assert.InRange(multiplier, 1.01m, 2.00m);
        }
    }

    [Theory]
    [InlineData(90)]
    [InlineData(95)]
    [InlineData(99)]
    public void GenerateMultiplier_WhenProbabilityIsBigWin_ReturnsMultiplierBetween2_00And10_00(int probability)
    {
        var payoutMultiplier = new PayoutMultiplier();

        for (var i = 0; i < 100; i++)
        {
            var multiplier = payoutMultiplier.GenerateMultiplier(probability);

            Assert.InRange(multiplier, 2.00m, 10.00m);
        }
    }
}
