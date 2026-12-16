using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using NSubstitute;

namespace FrameAgricultureApi.Test.UnitTests;

public class FertiliserApplicationInputLookupTests
{
    // Cached results from J9 and J67:J78 of each _Helper sheet in
    // FRAME_SyntheticFertiliserApplication_Arable_Assurance_V0.xlsx.
    public static TheoryData<FertiliserType, decimal, decimal[]> WorkbookFactors => new()
    {
        { FertiliserType.Urea, 0.004325581201207m, new decimal[] { 0.062057223712603m, 0.060780372886103m, 0.078436620968173m, 0.133993453480472m, 0.147570632044798m, 0.208134m, 0.208134m, 0.208134m, 0.22955166m, 0.136739399712362m, 0.120430032860746m, 0.065959500341149m } },
        { FertiliserType.CalciumAmmoniumNitrate, 0.014898333372523m, new decimal[] { 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m, 0.018m } },
        { FertiliserType.UreaAmmoniumNitrate, 0.004325581201207m, new decimal[] { 0.031718136564219m, 0.031065523919564m, 0.040089828494844m, 0.068485542890019m, 0.075424989711786m, 0.1063796m, 0.1063796m, 0.1063796m, 0.117326404m, 0.069889026519651m, 0.061553127906603m, 0.033712633507699m } },
    };

    [Theory]
    [MemberData(nameof(WorkbookFactors))]
    public void GetEmissionFactors_MatchesWorkbookHelpers(FertiliserType fertiliserType,
        decimal expected_N2O_N_Factor, decimal[] expected_NH3_Factors)
    {
        var (helper, physicalLookup, fertiliserLookup) = CreateHelper();
        var physical = helper.GetPhysicalInputs(1036);

        var actual = helper.GetEmissionFactors(physical, fertiliserType, 250m, Applications(), true);

        Assert.Equal(expected_N2O_N_Factor, actual.N2O_N_EmissionFactor, 12);
        Assert.Equal(12, actual.NH3_N_MonthlyEmissionFactor.Count);
        foreach (var month in CalculationConstants.MonthsOfYear)
        {
            Assert.Equal(expected_NH3_Factors[(int)month], actual.NH3_N_MonthlyEmissionFactor[month], 12);
        }
        Assert.Equal(0.01m, actual.IpccEf1);
        Assert.Equal(0.014m, actual.IpccEf4);
        Assert.Equal(0.0075m, actual.IpccEf5);
        Assert.Equal(0.3m, actual.FracLeach);
        Assert.Equal(0.4m, actual.NO_N_Ratio);
        Assert.Equal(3m, actual.N2_N_Ratio);
        physicalLookup.Received(1).GetByCell(1036);
        foreach (var parameter in new[] { "IPCCEF1", "IPCCEF4", "IPCCEF5", "FracLeach", "Ratio_NON", "Ratio_N2N" })
        {
            fertiliserLookup.Received(1).GetEmissionFactor(parameter);
        }
    }

    [Fact]
    public void GetPhysicalInputs_PreservesWorkbookMonthlyOrderAndProbabilityScale()
    {
        var (helper, physicalLookup, fertiliserLookup) = CreateHelper();
        var actual = helper.GetPhysicalInputs(1036);

        Assert.Equal(1036, actual.GridCell);
        Assert.Equal(1103.62m, actual.AnnualAverageRainfall);
        Assert.Equal(new decimal[] { 5.17m, 5.02m, 6.86m, 8.5m, 11.42m, 14.05m, 16.04m, 15.95m, 13.92m, 10.87m, 7.73m, 5.61m },
            CalculationConstants.MonthsOfYear.Select(month => actual.MonthlyTemperatures[month]));
        Assert.Equal(new decimal[] { 117.96m, 85.81m, 84.16m, 67.37m, 68.59m, 62.57m, 75.599999999999994m, 78.08m, 82.46m, 130.51m, 122.63m, 127.89m },
            CalculationConstants.MonthsOfYear.Select(month => actual.MonthlyRainfall[month]));
        Assert.Equal(new decimal[] { 0.21m, 0.12m, 0.09m, 0.07m, 0.06m, 0.45m }, actual.RainfallEventProbabilities);
        physicalLookup.Received(1).GetByCell(1036);
        fertiliserLookup.DidNotReceiveWithAnyArgs().GetEmissionFactor(default!);
    }

    [Theory]
    [InlineData(FertiliserType.Urea, false)]
    [InlineData(FertiliserType.UreaAmmoniumNitrate, false)]
    [InlineData(FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, false)]
    [InlineData(FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, true)]
    public void GetEmissionFactors_AppliesWorkbookSoilOverride(FertiliserType fertiliserType, bool alkalineSoil)
    {
        var (helper, _, _) = CreateHelper();
        var actual = helper.GetEmissionFactors(helper.GetPhysicalInputs(1036), fertiliserType,
            250m, Applications(), alkalineSoil);

        Assert.All(actual.NH3_N_MonthlyEmissionFactor.Values, factor => Assert.Equal(0.018m, factor));
    }

    [Fact]
    public void GetEmissionFactors_UsesReferenceLookupValuesWithoutRescaling()
    {
        var (helper, _, fertiliserLookup) = CreateHelper();
        fertiliserLookup.GetEmissionFactor("IPCCEF1").Returns(0.02m);
        fertiliserLookup.GetEmissionFactor("FracLeach").Returns(0.25m);
        fertiliserLookup.GetEmissionFactor("Ratio_N2N").Returns(4m);

        var actual = helper.GetEmissionFactors(helper.GetPhysicalInputs(1036), FertiliserType.Urea,
            250m, Applications(), true);

        Assert.Equal(0.02m, actual.IpccEf1);
        Assert.Equal(0.25m, actual.FracLeach);
        Assert.Equal(4m, actual.N2_N_Ratio);
    }

    [Fact]
    public void GetEmissionFactors_ZeroApplication_ReturnsZero_N2O_N_Factor()
    {
        var (helper, _, _) = CreateHelper();
        var applications = CalculationConstants.MonthsOfYear.ToDictionary(month => month, _ => 0m);
        var actual = helper.GetEmissionFactors(helper.GetPhysicalInputs(1036), FertiliserType.Urea,
            0m, applications, true);

        Assert.Equal(0m, actual.N2O_N_EmissionFactor);
    }

    [Fact]
    public void GetEmissionFactors_RejectsMissingMonth()
    {
        var (helper, _, _) = CreateHelper();
        var applications = Applications();
        applications.Remove(Month.December);

        Assert.Throws<ArgumentException>(() => helper.GetEmissionFactors(helper.GetPhysicalInputs(1036),
            FertiliserType.Urea, 250m, applications, true));
    }

    [Fact]
    public void GetEmissionFactors_RejectsPercentageRainfallProbabilities()
    {
        var (helper, _, _) = CreateHelper();
        var physical = helper.GetPhysicalInputs(1036);
        physical.RainfallEventProbabilities[0] = 21m;

        Assert.Throws<ArgumentException>(() => helper.GetEmissionFactors(physical,
            FertiliserType.Urea, 250m, Applications(), true));
    }

    private static Dictionary<Month, decimal> Applications()
    {
        var applications = CalculationConstants.MonthsOfYear.ToDictionary(month => month, _ => 0m);
        applications[Month.April] = 100m;
        applications[Month.September] = 50m;
        applications[Month.November] = 100m;
        return applications;
    }

    private static (FertiliserApplicationInputLookup Helper, IPhysicalLookup PhysicalLookup,
        IFertiliserLookup FertiliserLookup) CreateHelper()
    {
        // D8, D11:D22, D24:D29 and D31:D42 of Urea_EF_Helper (grid cell C2 = 1036).
        var physicalLookup = Substitute.For<IPhysicalLookup>();
        physicalLookup.GetByCell(1036).Returns(new PhysicalData
        {
            Cell = 1036,
            AnnualRainfall = 1103.62m,
            JanuaryTemperature = 5.17m,
            FebruaryTemperature = 5.02m,
            MarchTemperature = 6.86m,
            AprilTemperature = 8.5m,
            MayTemperature = 11.42m,
            JuneTemperature = 14.05m,
            JulyTemperature = 16.04m,
            AugustTemperature = 15.95m,
            SeptemberTemperature = 13.92m,
            OctoberTemperature = 10.87m,
            NovemberTemperature = 7.73m,
            DecemberTemperature = 5.61m,
            JanuaryRainfall = 117.96m,
            FebruaryRainfall = 85.81m,
            MarchRainfall = 84.16m,
            AprilRainfall = 67.37m,
            MayRainfall = 68.59m,
            JuneRainfall = 62.57m,
            JulyRainfall = 75.599999999999994m,
            AugustRainfall = 78.08m,
            SeptemberRainfall = 82.46m,
            OctoberRainfall = 130.51m,
            NovemberRainfall = 122.63m,
            DecemberRainfall = 127.89m,
            EventLag1 = 0.21m,
            EventLag2 = 0.12m,
            EventLag3 = 0.09m,
            EventLag4 = 0.07m,
            EventLag5 = 0.06m,
            EventLag6 = 0.45m,
        });
        var fertiliserLookup = Substitute.For<IFertiliserLookup>();
        fertiliserLookup.GetEmissionFactor("IPCCEF1").Returns(0.01m);
        fertiliserLookup.GetEmissionFactor("IPCCEF4").Returns(0.014m);
        fertiliserLookup.GetEmissionFactor("IPCCEF5").Returns(0.0075m);
        fertiliserLookup.GetEmissionFactor("FracLeach").Returns(0.3m);
        fertiliserLookup.GetEmissionFactor("Ratio_NON").Returns(0.4m);
        fertiliserLookup.GetEmissionFactor("Ratio_N2N").Returns(3m);
        return (new FertiliserApplicationInputLookup(physicalLookup, fertiliserLookup), physicalLookup, fertiliserLookup);
    }
}