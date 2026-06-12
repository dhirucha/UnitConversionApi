using FluentAssertions;
using UnitConversionApi.Services.Converters;

namespace UnitConversionApi.Tests.Converters;

public class LengthConverterTests
{
    private readonly LengthConverter _converter = new();

    [Fact]
    public void Convert_MeterToFoot_ReturnsCorrectValue()
    {
        // Arrange
        double value = 1;

        // Act
        double result = _converter.Convert(
            value,
            "Meter",
            "Foot");

        // Assert
        result.Should()
              .BeApproximately(3.2808, 0.0001);
    }

    [Fact]
    public void Convert_KilometerToMile_ReturnsCorrectValue()
    {
        // Arrange
        double value = 1;

        // Act
        double result = _converter.Convert(
            value,
            "Kilometer",
            "Mile");

        // Assert
        result.Should()
              .BeApproximately(0.6214, 0.0001);
    }

    [Fact]
    public void Convert_InvalidUnit_ThrowsArgumentException()
    {
        // Act
        Action action = () => _converter.Convert(
            1,
            "LightYear",
            "Meter");

        // Assert
        action.Should()
              .Throw<ArgumentException>()
              .WithMessage("Unsupported unit:*");
    }
}