using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using NSubstitute;

namespace FrameAgricultureApi.Test.UnitTests;

public class FertiliserMitigationTests
{
    [Fact]
    public void CalculateMitigation_CombinesRemainingEmissionsForEachOutput()
    {
        var lookup = Substitute.For<IFertiliserMitigationLookup>();
        lookup.GetReductionFactors(ComponentType.FertiliserApplication, FertiliserType.Urea,
            MitigationMethod.NitrificationInhibitor).Returns(new FertiliserMitigationReductionFactors(20m, 45m, 0m, 100m, -10m));
        lookup.GetReductionFactors(ComponentType.FertiliserApplication, FertiliserType.Urea,
            MitigationMethod.UreaseInhibitor).Returns(new FertiliserMitigationReductionFactors(50m, 10m, 25m, 20m, 30m));

        var factors = FertiliserEquations.CalculateMitigation(
            new List<MitigationMethod> { MitigationMethod.NitrificationInhibitor, MitigationMethod.UreaseInhibitor },
            ComponentType.FertiliserApplication, FertiliserType.Urea, lookup);

        Assert.Equal(0.4m, factors.NH3_ReductionFactor);
        Assert.Equal(0.495m, factors.LeachingReductionFactor);
        Assert.Equal(0.75m, factors.CH4_ReductionFactor);
        Assert.Equal(0m, factors.MineralisationReductionFactor);
        Assert.Equal(0.77m, factors.N2O_ReductionFactor);
    }

    [Fact]
    public void CalculateMitigation_NoMethods_ReturnsUnchangedEmissions()
    {
        var lookup = Substitute.For<IFertiliserMitigationLookup>();

        var factors = FertiliserEquations.CalculateMitigation(new List<MitigationMethod>(),
            ComponentType.FertiliserApplication, FertiliserType.Urea, lookup);

        Assert.Equal(1m, factors.NH3_ReductionFactor);
        Assert.Equal(1m, factors.LeachingReductionFactor);
        Assert.Equal(1m, factors.CH4_ReductionFactor);
        Assert.Equal(1m, factors.MineralisationReductionFactor);
        Assert.Equal(1m, factors.N2O_ReductionFactor);
        lookup.DidNotReceiveWithAnyArgs().GetReductionFactors(default, default, default);
    }
}