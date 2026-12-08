using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Outputs;

/// <summary>Grid-cell climate inputs used by the fertiliser workbook's emission-factor helpers.</summary>
public class FertiliserApplicationPhysicalInputLookupOutput
{
    public required int GridCell { get; init; }

    /// <summary>Annual average rainfall in millimetres.</summary>
    public required decimal AnnualAverageRainfall { get; init; }

    /// <summary>Monthly mean temperatures in degrees Celsius, keyed by month.</summary>
    public required Dictionary<Month, decimal> MonthlyTemperatures { get; init; }

    /// <summary>Monthly rainfall in millimetres, keyed by month.</summary>
    public required Dictionary<Month, decimal> MonthlyRainfall { get; init; }

    /// <summary>Rainfall-event probabilities as proportions for days one to six after application.</summary>
    public required decimal[] RainfallEventProbabilities { get; init; }
}