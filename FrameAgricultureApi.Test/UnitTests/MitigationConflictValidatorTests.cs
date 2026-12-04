using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using NSubstitute;

namespace FrameAgricultureApi.Test.UnitTests;

public class MitigationConflictValidatorTests
{
    [Fact]
    public void LoadedConflicts_AreRecognisedInBothDirections()
    {
        var lookup = Substitute.For<IMitigationConflictLookup>();
        lookup.GetConflicts().Returns(new[]
        {
            (MitigationMethod.RigidCover, MitigationMethod.NaturalCrust)
        });
        var validator = new MitigationConflictValidator(lookup);

        Assert.True(validator.HasConflict(MitigationMethod.NaturalCrust, MitigationMethod.RigidCover));
        Assert.True(validator.HasConflict(MitigationMethod.RigidCover, MitigationMethod.NaturalCrust));
        Assert.False(validator.HasConflict(MitigationMethod.NaturalCrust, MitigationMethod.TrailingHose));
        lookup.Received(1).GetConflicts();
    }

    [Fact]
    public void EmptyLookup_DoesNotIntroduceConflicts()
    {
        var lookup = Substitute.For<IMitigationConflictLookup>();
        lookup.GetConflicts().Returns(Array.Empty<(MitigationMethod, MitigationMethod)>());
        var validator = new MitigationConflictValidator(lookup);

        Assert.False(validator.HasConflict(MitigationMethod.NaturalCrust, MitigationMethod.RigidCover));
    }
}