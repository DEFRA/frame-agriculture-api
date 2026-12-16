using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Core.Lookups;

/// <summary>
/// Provides conflicting mitigation method pairs independently of storage.
/// </summary>
public interface IMitigationConflictLookup
{
    IReadOnlyList<(MitigationMethod OptionA, MitigationMethod OptionB)> GetConflicts();
}