using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Lookups;

/// <summary>
/// Provides reference values for cover crops independently of storage.
/// </summary>
public interface ICoverCropLookup
{
    decimal GetValue(CoverCropType coverCropType, string item);
}