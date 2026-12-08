using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Constants;

/// <summary>
/// Shared constant values used in calculations.
/// </summary>
public static class CalculationConstants
{
    /// <summary>
    /// Months of the year ordered January to December.
    /// </summary>
    public static IReadOnlyList<Month> MonthsOfYear { get; } = Array.AsReadOnly(Enum.GetValues<Month>());

    /// <summary>
    /// Number of days in a week.
    /// </summary>
    public const int DaysPerWeek = 7;

    /// <summary>
    /// Number of months in a year.
    /// </summary>
    public const int MonthsPerYear = 12;

    /// <summary>
    /// Number of days in a non-leap year, used for annualisation.
    /// </summary>
    public const int DaysPerYear = 365;

    /// <summary>
    /// The percentage representing the whole amount.
    /// </summary>
    public const decimal FullPercentage = 100m;

    /// <summary>
    /// Multiplier for converting a percentage to a proportion.
    /// </summary>
    public const decimal PercentageToProportion = 0.01m;
}