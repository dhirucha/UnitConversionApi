using UnitConversionApi.Services.Interfaces;

namespace UnitConversionApi.Services.Converters;

public class LengthConverter : IUnitConverter
{
    public string Category => "Length";

    private readonly Dictionary<string, double> _meterConversions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "Meter", 1 },
            { "Kilometer", 1000 },
            { "Foot", 0.3048 },
            { "Inch", 0.0254 },
            { "Mile", 1609.34 }
        };

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        if (!_meterConversions.ContainsKey(fromUnit))
            throw new ArgumentException($"Unsupported unit: {fromUnit}");

        if (!_meterConversions.ContainsKey(toUnit))
            throw new ArgumentException($"Unsupported unit: {toUnit}");

        double valueInMeters =
            value * _meterConversions[fromUnit];

        return valueInMeters /
               _meterConversions[toUnit];
    }
}