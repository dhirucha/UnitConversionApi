using FluentAssertions;
using UnitConversionApi.Services.Converters;

namespace UnitConversionApi.Tests.Converters;

public class WeightConverterTests
{
    private readonly WeightConverter _converter = new();

    [Fact]
    public void Convert_KilogramToPound_ReturnsCorrectValue()
    {
        double result = _converter.Convert(
            1,
            "Kilogram",
            "Pound");

        result.Should()
              .BeApproximately(2.2046, 0.0001);
    }

    [Fact]
    public void Convert_GramToKilogram_ReturnsCorrectValue()
    {
        double result = _converter.Convert(
            1000,
            "Gram",
            "Kilogram");

        result.Should().Be(1);
    }

    [Fact]
    public void Convert_InvalidUnit_ThrowsArgumentException()
    {
        Action action = () => _converter.Convert(
            1,
            "Stone",
            "Kilogram");

        action.Should()
              .Throw<ArgumentException>()
              .WithMessage("Unsupported unit:*");
    }
}