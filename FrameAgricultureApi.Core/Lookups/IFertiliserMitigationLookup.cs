using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Lookups;

/// <summary>
/// Provides fertiliser mitigation reduction percentages independently of storage.
/// </summary>
public interface IFertiliserMitigationLookup
{
    FertiliserMitigationReductionFactors GetReductionFactors(ComponentType component, FertiliserType fertiliserType,
        MitigationMethod mitigationMethod);
}