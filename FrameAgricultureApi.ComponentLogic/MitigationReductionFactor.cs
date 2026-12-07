namespace FrameAgricultureApi.ComponentLogic;

/// <summary>
/// Combined remaining-emissions multipliers calculated from database reduction percentages.
/// </summary>
public class MitigationReductionFactor
{
    /// <summary>NH3 remaining-emissions multiplier.</summary>
    public decimal NH3_ReductionFactor { get; set; }

    /// <summary>Leaching remaining-emissions multiplier.</summary>
    public decimal LeachingReductionFactor { get; set; }

    /// <summary>CH4 remaining-emissions multiplier.</summary>
    public decimal CH4_ReductionFactor { get; set; }

    /// <summary>Mineralisation remaining-emissions multiplier.</summary>
    public decimal MineralisationReductionFactor { get; set; }

    /// <summary>N2O remaining-emissions multiplier.</summary>
    public decimal N2O_ReductionFactor { get; set; }
}