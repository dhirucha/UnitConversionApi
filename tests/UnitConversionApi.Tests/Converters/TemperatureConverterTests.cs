using FluentAssertions;
using UnitConversionApi.Services.Converters;

namespace UnitConversionApi.Tests.Converters;

public class TemperatureConverterTests
{
    private readonly TemperatureConverter _converter = new();

    [Fact]
    public void Convert_CelsiusToFahrenheit_ReturnsCorrectValue()
    {
        double result = _converter.Convert(
            100,
            "Celsius",
            "Fahrenheit");

        result.Should().Be(212);
    }

    [Fact]
    public void Convert_FahrenheitToCelsius_ReturnsCorrectValue()
    {
        double result = _converter.Convert(
            32,
            "Fahrenheit",
            "Celsius");

        result.Should().Be(0);
    }

    [Fact]
    public void Convert_CelsiusToKelvin_ReturnsCorrectValue()
    {
        double result = _converter.Convert(
            0,
            "Celsius",
            "Kelvin");

        result.Should()
              .BeApproximately(273.15, 0.01);
    }

    [Fact]
    public void Convert_InvalidUnit_ThrowsArgumentException()
    {
        Action action = () => _converter.Convert(
            0,
            "Rankine",
            "Celsius");

        action.Should()
              .Throw<ArgumentException>();
    }
}