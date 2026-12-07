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

        var factors = FertiliserFunctions.CalculateMitigation(
            new List<MitigationMethod> { MitigationMethod.NitrificationInhibitor, MitigationMethod.UreaseInhibitor },
            ComponentType.FertiliserApplication, FertiliserType.Urea, lookup);

        Assert.Equal(0.4m, factors.NH3_RF);
        Assert.Equal(0.495m, factors.LeachingRF);
        Assert.Equal(0.75m, factors.CH4_RF);
        Assert.Equal(0m, factors.MineralisationRF);
        Assert.Equal(0.77m, factors.N2O_RF);
    }

    [Fact]
    public void CalculateMitigation_NoMethods_ReturnsUnchangedEmissions()
    {
        var lookup = Substitute.For<IFertiliserMitigationLookup>();

        var factors = FertiliserFunctions.CalculateMitigation(new List<MitigationMethod>(),
            ComponentType.FertiliserApplication, FertiliserType.Urea, lookup);

        Assert.Equal(1m, factors.NH3_RF);
        Assert.Equal(1m, factors.LeachingRF);
        Assert.Equal(1m, factors.CH4_RF);
        Assert.Equal(1m, factors.MineralisationRF);
        Assert.Equal(1m, factors.N2O_RF);
        lookup.DidNotReceiveWithAnyArgs().GetReductionFactors(default, default, default);
    }
}