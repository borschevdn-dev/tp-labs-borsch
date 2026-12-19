
using TrigCalculator.Core;

namespace TrigCalculator.Tests;

public class TrigonometryCalculatorTests
{
    private readonly MemoryCalculationLogger _logger = new();
    private TrigonometryCalculator CreateCalculator()
        => new(_logger);

    [Fact]
    public void Sin_Zero_ReturnsZero()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateSin(0, 0.000001, AngleUnit.Radians);

        Assert.Equal(0, result, 6);
    }

    [Fact]
    public void Sin_ThirtyDegrees_ReturnsHalf()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateSin(30, 0.000001, AngleUnit.Degrees);

        Assert.Equal(0.5, result, 6);
    }

    [Fact]
    public void Cos_Zero_ReturnsOne()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateCos(0, 0.000001, AngleUnit.Radians);

        Assert.Equal(1, result, 6);
    }

    [Fact]
    public void Cos_SixtyDegrees_ReturnsHalf()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateCos(60, 0.000001, AngleUnit.Degrees);

        Assert.Equal(0.5, result, 6);
    }

    [Fact]
    public void Tan_FortyFiveDegrees_ReturnsOne()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateTan(45, 0.000001, AngleUnit.Degrees);

        Assert.Equal(1, result, 5);
    }

    [Fact]
    public void Cot_FortyFiveDegrees_ReturnsOne()
    {
        var calculator = CreateCalculator();

        double result = calculator.CalculateCot(45, 0.000001, AngleUnit.Degrees);

        Assert.Equal(1, result, 5);
    }

    [Fact]
    public void Sin_EquivalentRadiansAndDegrees_ReturnsSameResult()
    {
        var calculator = CreateCalculator();

        double degreesResult = calculator.CalculateSin(
            30, 0.000001, AngleUnit.Degrees);

        double radiansResult = calculator.CalculateSin(
            Math.PI / 6, 0.000001, AngleUnit.Radians);

        Assert.Equal(degreesResult, radiansResult, 6);
    }

    [Fact]
    public void Sin_InvalidPrecision_ThrowsException()
    {
        var calculator = CreateCalculator();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            calculator.CalculateSin(30, 0, AngleUnit.Degrees));
    }

    [Fact]
    public void Tan_NinetyDegrees_ThrowsException()
    {
        var calculator = CreateCalculator();

        Assert.Throws<ArgumentException>(() =>
            calculator.CalculateTan(90, 0.000001, AngleUnit.Degrees));
    }

    [Fact]
    public void Cot_ZeroDegrees_ThrowsException()
    {
        var calculator = CreateCalculator();

        Assert.Throws<ArgumentException>(() =>
            calculator.CalculateCot(0, 0.000001, AngleUnit.Degrees));
    }

    [Fact]
    public void Calculation_AddsMessageToLogger()
    {
        var calculator = CreateCalculator();

        calculator.CalculateSin(30, 0.000001, AngleUnit.Degrees);

        Assert.Single(_logger.Messages);
        Assert.Contains("sin", _logger.Messages[0]);
    }

    [Fact]
    public void Sin_Infinity_ThrowsException()
    {
        var calculator = CreateCalculator();

        Assert.Throws<ArgumentException>(() =>
            calculator.CalculateSin(double.PositiveInfinity, 0.000001, AngleUnit.Radians));
    }
}
