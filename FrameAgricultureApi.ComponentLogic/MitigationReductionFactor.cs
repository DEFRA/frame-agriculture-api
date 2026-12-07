namespace FrameAgricultureApi.ComponentLogic;

/// <summary>
/// Combined remaining-emissions multipliers calculated from database reduction percentages.
/// </summary>
public class MitigationReductionFactor
{
    /// <summary>NH3 remaining-emissions multiplier.</summary>
    public decimal NH3_RF { get; set; }

    /// <summary>Leaching remaining-emissions multiplier.</summary>
    public decimal LeachingRF { get; set; }

    /// <summary>CH4 remaining-emissions multiplier.</summary>
    public decimal CH4_RF { get; set; }

    /// <summary>Mineralisation remaining-emissions multiplier.</summary>
    public decimal MineralisationRF { get; set; }

    /// <summary>N2O remaining-emissions multiplier.</summary>
    public decimal N2O_RF { get; set; }
}