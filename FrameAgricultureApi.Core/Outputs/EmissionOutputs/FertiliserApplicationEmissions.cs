using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Outputs;

/// <summary>
/// Core fertiliser application emissions and nitrogen applied.
/// Used for both mitigated and unmitigated fertiliser application calculations.
/// The nitrogen-applied output represents applied nitrogen rather than pollutant emissions.
/// </summary>
public class FertiliserApplicationEmissions : BaseEmissions
{
    /// <summary>
    /// Direct NH3-N, measured as nitrogen in kilograms per hectare.
    /// </summary>
    public FertiliserApplicationEmission Direct_NH3_N { get; set; } = new()
    {
        SummarisePollutantType = SummarisePollutantType.NH3,
        SummarisePathwayType = SummarisePathwayType.Direct,
        Unit = Units.Kilogram_NH3_N_PerHectare
    };

    /// <summary>
    /// Mitigated direct NH3-N, measured as nitrogen in kilograms per hectare.
    /// </summary>
    public FertiliserApplicationEmission MitigatedDirect_NH3_N { get; set; } = new()
    {
        SummarisePollutantType = SummarisePollutantType.NH3,
        SummarisePathwayType = SummarisePathwayType.IndirectDeposition,
        Unit = Units.Kilogram_NH3_N_PerHectare
    };

    /// <summary>
    /// Nitrogen applied, in kilograms of nitrogen per hectare.
    /// </summary>
    public FertiliserApplicationEmission N_Applied { get; set; } = new()
    {
        SummarisePollutantType = SummarisePollutantType.N,
        SummarisePathwayType = SummarisePathwayType.Direct,
        Unit = Units.Kilogram_N_PerHectare
    };

    /// <summary>
    /// Rounds core emissions and nitrogen-applied outputs to a fixed number of decimal places.
    /// </summary>
    /// <param name="decimalPlaces">Number of decimal places to use.</param>
    public void RoundEmissions(int decimalPlaces)
    {
        base.RoundCoreEmissions(decimalPlaces);

        foreach (var emission in GetAdditionalEmissions())
        {
            emission.Value = decimal.Round(emission.Value, decimalPlaces, MidpointRounding.AwayFromZero);
        }
    }

    private IEnumerable<FertiliserApplicationEmission> GetAdditionalEmissions()
    {
        yield return Direct_NH3_N;
        yield return N_Applied;
    }
}