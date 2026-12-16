namespace FrameAgricultureApi.Core.Lookups;

/// <summary>
/// Provides fertiliser emission factors and ratios independently of storage.
/// </summary>
public interface IFertiliserLookup
{
    decimal GetEmissionFactor(string parameter);
}