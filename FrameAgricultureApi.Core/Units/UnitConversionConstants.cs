namespace FrameAgricultureApi.Core;

/// <summary>
/// Multipliers for converting values between physical units.
/// </summary>
public static class UnitConversionConstants
{
    /// <summary>
    /// Multiplier for converting tonnes to kilograms.
    /// </summary>
    public const decimal TonnesToKilograms = 1000m;

    /// <summary>
    /// Multiplier for converting square metres to hectares, or kg/ha to kg/m².
    /// </summary>
    public const decimal SquareMetresToHectares = 0.0001m;
}