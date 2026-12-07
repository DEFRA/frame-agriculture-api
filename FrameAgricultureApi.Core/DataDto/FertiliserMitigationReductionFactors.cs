namespace FrameAgricultureApi.Core.DataDto;

/// <summary>
/// Reduction percentages from FertiliserMitigation, before conversion to multipliers.
/// </summary>
public record FertiliserMitigationReductionFactors(
    decimal NH3_RF,
    decimal LeachingRF,
    decimal CH4_RF,
    decimal MineralisationRF,
    decimal N2O_RF);