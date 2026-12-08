using FrameAgricultureApi.ComponentLogic;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Core.Outputs;
using NSubstitute;

namespace FrameAgricultureApi.Test.ComponentTests;

/// <summary>
/// Fertiliser application scenarios with supplied inputs and expected emission outputs.
/// </summary>
public class FertiliserApplicationTests
{
    public static IEnumerable<object[]> FertiliserApplicationEmissions_TestGenerator()
    {
        List<object[]> dataList = new();

        // Scenario 1: monthly NH3-N factors with a 70% NH3 reduction.
        FertiliserApplicationMitigatedEmissionsFertiliserRequest mitigatedInput = new()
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

        var mitigatedExpected = new FertiliserApplicationEmissions
        {
            N_Applied = { Value = 250m },
            Direct_N2O_N = { Value = 1.0814m },
            Direct_NH3_N = { Value = 34.70474m },
            MitigatedDirect_NH3_N = { Value = 10.41142m },
            Mitigated_NO3_N_Leached = { Value = 75.00000m },
            Direct_NO_N = { Value = 0.43256m },
            Direct_N2_N = { Value = 3.24419m },
            Indirect_N2O_N_Leached = { Value = 0.56250m },
            Indirect_N2O_N_Redeposition = { Value = 0.15182m }
        };
        // Monthly direct NH3-N expectations when monthly outputs are exposed:
        // April = 12.59538, September = 10.78893, November = 11.32042; other months = 0.
        dataList.Add([mitigatedInput, mitigatedExpected]);

        // Scenario 2: a constant monthly NH3-N factor with no mitigation.
        var noMitigationInput = new FertiliserApplicationMitigatedEmissionsFertiliserRequest
        {
            Inputs = new()
            {
                FertiliserType = FertiliserType.CalciumAmmoniumNitrate,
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
                N2O_N_EmissionFactor = 0.014898333m,
                FracLeach = 0.3m,
                IpccEf1 = 0.01m,
                IpccEf4 = 0.014m,
                IpccEf5 = 0.0075m,
                NH3_N_MonthlyEmissionFactor = new()
                {
                    [Month.January] = 0.018m,
                    [Month.February] = 0.018m,
                    [Month.March] = 0.018m,
                    [Month.April] = 0.018m,
                    [Month.May] = 0.018m,
                    [Month.June] = 0.018m,
                    [Month.July] = 0.018m,
                    [Month.August] = 0.018m,
                    [Month.September] = 0.018m,
                    [Month.October] = 0.018m,
                    [Month.November] = 0.018m,
                    [Month.December] = 0.018m
                }
            },
            MitigationFactors = new()
            {
                NH3_ReductionFactor = 0m,
                N2O_ReductionFactor = 0m,
                LeachingReductionFactor = 0m
            }
        };
        var noMitigationExpected = new FertiliserApplicationEmissions
        {
            N_Applied = { Value = 250m },
            Direct_N2O_N = { Value = 3.7246m },
            Direct_NH3_N = { Value = 4.23000m },
            MitigatedDirect_NH3_N = { Value = 4.23000m },
            Mitigated_NO3_N_Leached = { Value = 75.00000m },
            Direct_NO_N = { Value = 1.48983m },
            Direct_N2_N = { Value = 11.17375m },
            Indirect_N2O_N_Leached = { Value = 0.56250m },
            Indirect_N2O_N_Redeposition = { Value = 0.08008m }
        };
        // Monthly direct NH3-N expectations when monthly outputs are exposed:
        // April = 1.69200, September = 0.84600, November = 1.69200; other months = 0.
        dataList.Add([noMitigationInput, noMitigationExpected]);

        // Scenario 3: urea ammonium nitrate with a 44% NH3 reduction.
        var ureaAmmoniumNitrateInput = new FertiliserApplicationMitigatedEmissionsFertiliserRequest
        {
            Inputs = new()
            {
                FertiliserType = FertiliserType.UreaAmmoniumNitrate,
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
                    [Month.January] = 0.031718137m,
                    [Month.February] = 0.031065524m,
                    [Month.March] = 0.040089828m,
                    [Month.April] = 0.068485543m,
                    [Month.May] = 0.07542499m,
                    [Month.June] = 0.1063796m,
                    [Month.July] = 0.1063796m,
                    [Month.August] = 0.1063796m,
                    [Month.September] = 0.117326404m,
                    [Month.October] = 0.069889027m,
                    [Month.November] = 0.061553128m,
                    [Month.December] = 0.033712634m
                }
            },
            MitigationFactors = new()
            {
                NH3_ReductionFactor = 0.44m,
                N2O_ReductionFactor = 0m,
                LeachingReductionFactor = 0m
            }
        };
        var ureaAmmoniumNitrateExpected = new FertiliserApplicationEmissions
        {
            N_Applied = { Value = 250m },
            Direct_N2O_N = { Value = 1.0814m },
            Direct_NH3_N = { Value = 17.73798m },
            MitigatedDirect_NH3_N = { Value = 9.93327m },
            Mitigated_NO3_N_Leached = { Value = 75.00000m },
            Direct_NO_N = { Value = 0.43256m },
            Direct_N2_N = { Value = 3.24419m },
            Indirect_N2O_N_Leached = { Value = 0.56250m },
            Indirect_N2O_N_Redeposition = { Value = 0.14512m }
        };
        // Monthly direct NH3-N expectations when monthly outputs are exposed:
        // April = 6.43764, September = 5.51434, November = 5.78599; other months = 0.
        dataList.Add([ureaAmmoniumNitrateInput, ureaAmmoniumNitrateExpected]);
        return dataList;
    }

    [Theory]
    [MemberData(nameof(FertiliserApplicationEmissions_TestGenerator))]
    public void FertiliserApplicationEmissions_MatchesExpectedOutputs(
        FertiliserApplicationMitigatedEmissionsFertiliserRequest request,
        FertiliserApplicationEmissions expected)
    {
        var component = new FertiliserApplicationComponent(Substitute.For<IFertiliserMitigationLookup>());

        var actual = component.FertiliserApplicationEmissions(request);

        Assert.Multiple(
            () => Assert.Equal(expected.N_Applied.Value, actual.N_Applied.Value),
            () => Assert.Equal(expected.Direct_N2O_N.Value, actual.Direct_N2O_N.Value, 4),
            () => Assert.Equal(expected.Direct_NH3_N.Value, actual.Direct_NH3_N.Value, 5),
            () => Assert.Equal(expected.MitigatedDirect_NH3_N.Value, actual.MitigatedDirect_NH3_N.Value, 5),
            () => Assert.Equal(expected.Mitigated_NO3_N_Leached.Value, actual.Mitigated_NO3_N_Leached.Value, 5),
            () => Assert.Equal(expected.Direct_NO_N.Value, actual.Direct_NO_N.Value, 5),
            () => Assert.Equal(expected.Direct_N2_N.Value, actual.Direct_N2_N.Value, 5),
            () => Assert.Equal(expected.Indirect_N2O_N_Leached.Value, actual.Indirect_N2O_N_Leached.Value, 5),
            () => Assert.Equal(expected.Indirect_N2O_N_Redeposition.Value, actual.Indirect_N2O_N_Redeposition.Value, 5));
    }
}