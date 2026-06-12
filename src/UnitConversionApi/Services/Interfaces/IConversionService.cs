using UnitConversionApi.Models;

namespace UnitConversionApi.Services.Interfaces;

public interface IConversionService
{
    ConversionResponse Convert(
        ConversionRequest request);
}