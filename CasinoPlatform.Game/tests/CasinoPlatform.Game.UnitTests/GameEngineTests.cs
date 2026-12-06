using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Services;
using CasinoPlatform.Game.Domain.Enums;
using NSubstitute;

namespace CasinoPlatform.Game.UnitTests;

public class GameEngineTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(49)]
    public void Run_WhenRandomNumberIsBelow50_ReturnsLossWithZeroWinAmount(int randomNumber)
    {
        var randomGenerator = Substitute.For<IProbabilityGenerator>();
        randomGenerator.GenerateRandomNumber(Arg.Any<int>(), Arg.Any<int>()).Returns(randomNumber);

        var payoutMultiplier = Substitute.For<IPayoutMultiplier>();
        payoutMultiplier.GenerateMultiplier(Arg.Any<int>()).Returns(0m);

        var engine = new GameEngine(randomGenerator, payoutMultiplier);

        var result = engine.Run(10m);

        Assert.Equal(GameResult.Loss, result.Outcome);
        Assert.Equal(0m, result.Multiplier);
        Assert.Equal(0m, result.WinAmount);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(51)]
    [InlineData(90)]
    [InlineData(91)]
    [InlineData(99)]
    public void Run_WhenRandomNumberIsAtLeast50_ReturnsWinAndCalculatesWinAmount(int randomNumber)
    {
        const decimal betAmount = 10m;
        const decimal payoutMultiplierValue = 2.5m;

        var randomGenerator = Substitute.For<IProbabilityGenerator>();
        randomGenerator.GenerateRandomNumber(Arg.Any<int>(), Arg.Any<int>()).Returns(randomNumber);

        var payoutMultiplier = Substitute.For<IPayoutMultiplier>();
        payoutMultiplier.GenerateMultiplier(Arg.Any<int>()).Returns(payoutMultiplierValue);

        var engine = new GameEngine(randomGenerator, payoutMultiplier);

        var result = engine.Run(betAmount);

        Assert.Equal(GameResult.Win, result.Outcome);
        Assert.Equal(payoutMultiplierValue, result.Multiplier);
        Assert.Equal(betAmount * payoutMultiplierValue, result.WinAmount);
    }

    [Fact]
    public void Run_WhenLoss_DoesNotPayOutEvenWhenPayoutMultiplierReturnsNonZeroValue()
    {
        const decimal betAmount = 10m;
        const int randomNumber = 25;
        const decimal payoutMultiplierValue = 5m;

        var randomGenerator = Substitute.For<IProbabilityGenerator>();
        randomGenerator.GenerateRandomNumber(Arg.Any<int>(), Arg.Any<int>()).Returns(randomNumber);

        var payoutMultiplier = Substitute.For<IPayoutMultiplier>();
        payoutMultiplier.GenerateMultiplier(Arg.Any<int>()).Returns(payoutMultiplierValue);

        var engine = new GameEngine(randomGenerator, payoutMultiplier);

        var result = engine.Run(betAmount);

        Assert.Equal(GameResult.Loss, result.Outcome);
        Assert.Equal(0m, result.WinAmount);
    }

    [Fact]
    public void Run_CalculatesWinAmountUsingBetAmountAndMultiplier()
    {
        const decimal betAmount = 10m;
        const int randomNumber = 50;
        const decimal payoutMultiplierValue = 1.5m;

        var randomGenerator = Substitute.For<IProbabilityGenerator>();
        randomGenerator.GenerateRandomNumber(Arg.Any<int>(), Arg.Any<int>()).Returns(randomNumber);

        var payoutMultiplier = Substitute.For<IPayoutMultiplier>();
        payoutMultiplier.GenerateMultiplier(Arg.Any<int>()).Returns(payoutMultiplierValue);

        var engine = new GameEngine(randomGenerator, payoutMultiplier);

        var result = engine.Run(betAmount);

        Assert.Equal(15m, result.WinAmount);
    }
}
