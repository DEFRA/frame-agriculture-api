using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Outputs;

/// <summary>
/// Crop cultivation outputs from cover crop emission calculations.
/// </summary>
public class CoverCropOutput
{
    /// <summary>
    /// The agricultural sector associated with cover crops.
    /// </summary>
    public SectorType SectorType => SectorType.Crop;

    /// <summary>
    /// Calculated emissions and additional nitrogen outputs.
    /// </summary>
    public CoverCropEmissions Emissions { get; set; } = new();
}