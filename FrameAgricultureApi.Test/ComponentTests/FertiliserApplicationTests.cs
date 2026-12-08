using FrameAgricultureApi.ComponentLogic;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Core.Outputs;
using NSubstitute;

namespace FrameAgricultureApi.Test.ComponentTests;

/// <summary>
/// Legacy fertiliser application scenarios for the new request-based component.
/// Missing lookup values are deliberately marked with TODOs and 9999 placeholders.
/// These tests are skipped awaiting data licensing for certain lookup tables.
/// </summary>
public class FertiliserApplicationTests
{
    public static IEnumerable<object[]> FertiliserApplicationEmissions_TestGenerator()
    {
        List<object[]> dataList = new();

        FertiliserApplicationMitigatedEmissionsFertiliserRequest input = new()
        {
            Inputs = new()
            {
                FertiliserType = FertiliserType.Urea,
                FertiliserApplications = new()
                {
                    [Month.January] = 0m,
                    [Month.February] = 0m,
                    [Month.March] = 0m,
                    [Month.April] = 100m,
                    [Month.May] = 0m,
                    [Month.June] = 0m,
                    [Month.July] = 0m,
                    [Month.August] = 0m,
                    [Month.September] = 50m,
                    [Month.October] = 0m,
                    [Month.November] = 100m,
                    [Month.December] = 0m
                },
                Total_N_Applied = 250m,
                AcidicSoil = true,
                // Dummy climate values matching Physical.json, cell 1.
                AnnualAverageRainfall = 900m,
                MonthlyTemperatures = [4m, 5m, 7m, 9m, 12m, 15m, 17m, 16m, 13m, 10m, 7m, 5m],
                RainfallEventProbabilities = [0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m]
            },
            EmissionFactors = new()
            {
                NO_N_Ratio = 0.4m,
                N2_N_Ratio = 3m,
                N2O_N_EmissionFactor = 0.004325581m,
                FracLeach = 0.3m,
                IpccEf1 = 0.01m,
                IpccEf4 = 0.014m,
                IpccEf5 = 0.0075m,
                NH3_N_MonthlyEmissionFactor = new()
                {
                    [Month.January] = 0.062057224m,
                    [Month.February] = 0.060780373m,
                    [Month.March] = 0.078436621m,
                    [Month.April] = 0.133993453m,
                    [Month.May] = 0.147570632m,
                    [Month.June] = 0.208134m,
                    [Month.July] = 0.208134m,
                    [Month.August] = 0.208134m,
                    [Month.September] = 0.22955166m,
                    [Month.October] = 0.1367394m,
                    [Month.November] = 0.120430033m,
                    [Month.December] = 0.0659595m
                }
            },
            MitigationFactors = new()
            {
                NH3_ReductionFactor = 0.7m,
                N2O_ReductionFactor = 0.0m,
                LeachingReductionFactor = 0.0m
            }
        };

        dataList.Add([input]);
        return dataList;
    }

    [Theory]
    [MemberData(nameof(FertiliserApplicationEmissions_TestGenerator))]
    public void FertiliserApplicationEmissions_MatchesExpectedOutputs(
        FertiliserApplicationMitigatedEmissionsFertiliserRequest request)
    {
        var component = new FertiliserApplicationComponent(Substitute.For<IFertiliserMitigationLookup>());

        var actual = component.FertiliserApplicationEmissions(request);

        // TODO: Assert monthly direct NH3-N when the component exposes monthly outputs:
        // April = 12.59538, September = 10.78893, November = 11.32042 kg NH3-N/ha;
        // all other months = 0.
        // TODO: Assert the separate mitigated direct NH3-N output of 10.41142 kg NH3-N/ha
        // when it is exposed. Direct_NH3_N below is the annual total before mitigation.
        Assert.Multiple(
            () => Assert.Equal(250m, actual.N_Applied.Value),
            () => Assert.Equal(1.0814m, actual.Direct_N2O_N.Value, 4),
            () => Assert.Equal(34.70474m, actual.Direct_NH3_N.Value, 5),
            () => Assert.Equal(10.41142m, actual.MitigatedDirect_NH3_N.Value, 5),
            () => Assert.Equal(75.00000m, actual.Mitigated_NO3_N_Leached.Value, 5),
            () => Assert.Equal(0.43256m, actual.Direct_NO_N.Value, 5),
            () => Assert.Equal(3.24419m, actual.Direct_N2_N.Value, 5),
            () => Assert.Equal(0.56250m, actual.Indirect_N2O_N_Leached.Value, 5),
            () => Assert.Equal(0.15182m, actual.Indirect_N2O_N_Redeposition.Value, 5));
    }
}