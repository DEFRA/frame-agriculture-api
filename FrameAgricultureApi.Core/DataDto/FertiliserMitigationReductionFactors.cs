namespace FrameAgricultureApi.Core.DataDto;

/// <summary>
/// Reduction percentages from FertiliserMitigation, before conversion to multipliers.
/// </summary>
public record FertiliserMitigationReductionFactors(
    decimal NH3_ReductionFactor,
    decimal LeachingReductionFactor,
    decimal CH4_ReductionFactor,
    decimal MineralisationReductionFactor,
    decimal N2O_ReductionFactor);