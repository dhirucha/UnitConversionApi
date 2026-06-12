using UnitConversionApi.Services.Interfaces;

namespace UnitConversionApi.Services.Converters;

public class WeightConverter : IUnitConverter
{
    public string Category => "Weight";

    private readonly Dictionary<string, double> _kilogramConversions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "Kilogram", 1 },
            { "Gram", 0.001 },
            { "Pound", 0.453592 },
            { "Ounce", 0.0283495 }
        };

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        if (!_kilogramConversions.ContainsKey(fromUnit))
            throw new ArgumentException($"Unsupported unit: {fromUnit}");

        if (!_kilogramConversions.ContainsKey(toUnit))
            throw new ArgumentException($"Unsupported unit: {toUnit}");

        double valueInKilograms =
            value * _kilogramConversions[fromUnit];

        return valueInKilograms /
               _kilogramConversions[toUnit];
    }
}