using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>
/// Checks mitigation method pairs against conflicts loaded from reference data.
/// </summary>
public class MitigationConflictValidator
{
    private readonly HashSet<(MitigationMethod, MitigationMethod)> _conflicts = new();

    public MitigationConflictValidator(IMitigationConflictLookup conflictLookup)
    {
        ArgumentNullException.ThrowIfNull(conflictLookup);

        foreach (var conflict in conflictLookup.GetConflicts())
        {
            AddConflict(conflict.OptionA, conflict.OptionB);
        }
    }

    private static (MitigationMethod, MitigationMethod) Normalise(MitigationMethod methodA, MitigationMethod methodB)
    {
        return methodA <= methodB ? (methodA, methodB) : (methodB, methodA);
    }

    public void AddConflict(MitigationMethod methodA, MitigationMethod methodB)
    {
        _conflicts.Add(Normalise(methodA, methodB));
    }

    public bool HasConflict(MitigationMethod methodA, MitigationMethod methodB)
    {
        return _conflicts.Contains(Normalise(methodA, methodB));
    }
}