using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Test.UnitTests;

/// <summary>
/// Workbook equation checks for FertiliserEquations.
/// Workbook cases use cached results from FRAME_SyntheticFertiliserApplication_Arable_Assurance_V0.xlsx.
/// Intermediate NH3 modifiers use percentages; final factors and leaching inputs use proportions.
/// </summary>
public class FertiliserEquationsTests
{
    // Urea_EF_Helper, CAN_EF_Helper and UAN_EF_Helper: D24:D29.
    private static decimal[] RainfallEventProbabilities => [0.21m, 0.12m, 0.09m, 0.07m, 0.06m, 0.45m];

    // All three main sheets: E46 (N applied), E23 (leaching proportion), E63 (NO3-N leached).
    public static TheoryData<decimal, decimal, decimal> NO3_N_LeachedCases => new()
    {
        { 250m, 0.3m, 75m },
    };

    // Urea_EF_Helper, CAN_EF_Helper and UAN_EF_Helper: J13.
    public static TheoryData<FertiliserType, decimal> Base_NH3_EmissionFactorCases => new()
    {
        { FertiliserType.Urea, 45m },
        { FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { FertiliserType.UreaAmmoniumNitrate, 23m },
    };

    // Urea_EF_Helper and UAN_EF_Helper: rate J15:J26, rainfall J28:J39, temperature J41:J52.
    public static TheoryData<decimal, decimal, decimal> NH3_EmissionFactorRateModificationCases => new()
    {
        { 0m, 45m, 27.9m },
        { 100m, 45m, 37.971000000000004m },
        { 50m, 45m, 30.771000000000004m },
        { 0m, 23m, 14.26m },
        { 100m, 23m, 19.407400000000003m },
        { 50m, 23m, 15.727400000000001m },
    };

    public static TheoryData<decimal, decimal> NH3_EmissionFactorRainfallEventModificationCases => new()
    {
        { 27.9m, 20.813399999999998m },
        { 37.971000000000004m, 28.326366000000004m },
        { 30.771000000000004m, 22.955166000000002m },
        { 14.26m, 10.63796m },
        { 19.407400000000003m, 14.477920400000002m },
        { 15.727400000000001m, 11.732640400000001m },
    };

    public static TheoryData<decimal, decimal, decimal> NH3_EmissionFactorTemperatureModificationCases => new()
    {
        { 20.813399999999998m, 5.17m, 6.205722371260318m },
        { 28.326366000000004m, 8.5m, 13.399345348047243m },
        { 22.955166000000002m, 13.92m, 22.955166000000002m },
        { 10.63796m, 5.17m, 3.171813656421941m },
        { 14.477920400000002m, 8.5m, 6.848554289001925m },
        { 11.732640400000001m, 13.92m, 11.732640400000001m },
    };

    // Main sheets: E9/E31/E52 (April), E14/E36/E57 (September), E16/E38/E59 (November).
    public static TheoryData<decimal, decimal, decimal> Fertiliser_NH3_EmissionCases => new()
    {
        { 100m, 0.133993453480472m, 12.595384627164407m },
        { 50m, 0.22955166m, 10.78892802m },
        { 100m, 0.120430032860746m, 11.320423088910109m },
        { 100m, 0.018m, 1.692m },
        { 50m, 0.018m, 0.846m },
        { 100m, 0.018m, 1.692m },
        { 100m, 0.068485542890019m, 6.437641031661808m },
        { 50m, 0.117326404m, 5.514340988m },
        { 100m, 0.061553127906603m, 5.785994023220723m },
    };

    // Helper sheets: D5, D8 and J9.
    public static TheoryData<FertiliserType, decimal> N2O_N_EmissionFactorCases => new()
    {
        { FertiliserType.Urea, 0.004325581201207m },
        { FertiliserType.CalciumAmmoniumNitrate, 0.014898333372523m },
        { FertiliserType.UreaAmmoniumNitrate, 0.004325581201207m },
    };

    // Helper sheets: D44:D55, D11:D22 and final proportional factors J67:J78.
    public static TheoryData<FertiliserType, Month, decimal, decimal, decimal> Monthly_NH3_FactorCases => new()
    {
        { FertiliserType.Urea, Month.January, 0m, 5.17m, 0.062057223712603m },
        { FertiliserType.Urea, Month.February, 0m, 5.02m, 0.060780372886103m },
        { FertiliserType.Urea, Month.March, 0m, 6.86m, 0.078436620968173m },
        { FertiliserType.Urea, Month.April, 100m, 8.5m, 0.133993453480472m },
        { FertiliserType.Urea, Month.May, 0m, 11.42m, 0.147570632044798m },
        { FertiliserType.Urea, Month.June, 0m, 14.05m, 0.208134m },
        { FertiliserType.Urea, Month.July, 0m, 16.04m, 0.208134m },
        { FertiliserType.Urea, Month.August, 0m, 15.95m, 0.208134m },
        { FertiliserType.Urea, Month.September, 50m, 13.92m, 0.22955166m },
        { FertiliserType.Urea, Month.October, 0m, 10.87m, 0.136739399712362m },
        { FertiliserType.Urea, Month.November, 100m, 7.73m, 0.120430032860746m },
        { FertiliserType.Urea, Month.December, 0m, 5.61m, 0.065959500341149m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.January, 0m, 5.17m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.February, 0m, 5.02m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.March, 0m, 6.86m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.April, 100m, 8.5m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.May, 0m, 11.42m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.June, 0m, 14.05m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.July, 0m, 16.04m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.August, 0m, 15.95m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.September, 50m, 13.92m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.October, 0m, 10.87m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.November, 100m, 7.73m, 0.018m },
        { FertiliserType.CalciumAmmoniumNitrate, Month.December, 0m, 5.61m, 0.018m },
        { FertiliserType.UreaAmmoniumNitrate, Month.January, 0m, 5.17m, 0.031718136564219m },
        { FertiliserType.UreaAmmoniumNitrate, Month.February, 0m, 5.02m, 0.031065523919564m },
        { FertiliserType.UreaAmmoniumNitrate, Month.March, 0m, 6.86m, 0.040089828494844m },
        { FertiliserType.UreaAmmoniumNitrate, Month.April, 100m, 8.5m, 0.068485542890019m },
        { FertiliserType.UreaAmmoniumNitrate, Month.May, 0m, 11.42m, 0.075424989711786m },
        { FertiliserType.UreaAmmoniumNitrate, Month.June, 0m, 14.05m, 0.1063796m },
        { FertiliserType.UreaAmmoniumNitrate, Month.July, 0m, 16.04m, 0.1063796m },
        { FertiliserType.UreaAmmoniumNitrate, Month.August, 0m, 15.95m, 0.1063796m },
        { FertiliserType.UreaAmmoniumNitrate, Month.September, 50m, 13.92m, 0.117326404m },
        { FertiliserType.UreaAmmoniumNitrate, Month.October, 0m, 10.87m, 0.069889026519651m },
        { FertiliserType.UreaAmmoniumNitrate, Month.November, 100m, 7.73m, 0.061553127906603m },
        { FertiliserType.UreaAmmoniumNitrate, Month.December, 0m, 5.61m, 0.033712633507699m },
    };
    [Theory]
    [MemberData(nameof(NO3_N_LeachedCases))]
    public void NO3_N_Leached_AllOutputsCorrect(decimal rate_N, decimal leachingFraction, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.NO3_N_Leached(rate_N, leachingFraction));
    }

    [Theory]
    [MemberData(nameof(Base_NH3_EmissionFactorCases))]
    public void Base_NH3_EmissionFactor_AllOutputsCorrect(FertiliserType fertiliserType, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.Base_NH3_EmissionFactor(fertiliserType));
    }

    [Theory]
    [MemberData(nameof(NH3_EmissionFactorRateModificationCases))]
    public void NH3_EmissionFactorRateModification_AllOutputsCorrect(decimal rate_N, decimal currentFactor, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.NH3_EmissionFactorRateModification(rate_N, currentFactor), 12);
    }

    [Theory]
    [MemberData(nameof(NH3_EmissionFactorRainfallEventModificationCases))]
    public void NH3_EmissionFactorRainfallEventModification_AllOutputsCorrect(decimal currentFactor, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.NH3_EmissionFactorRainfallEventModification(
            RainfallEventProbabilities, currentFactor), 12);
    }

    [Theory]
    [MemberData(nameof(NH3_EmissionFactorTemperatureModificationCases))]
    public void NH3_EmissionFactorTemperatureModification_AllOutputsCorrect(decimal currentFactor, decimal temperature, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.NH3_EmissionFactorTemperatureModification(currentFactor, temperature), 12);
    }

    [Theory]
    [MemberData(nameof(Fertiliser_NH3_EmissionCases))]
    public void Fertiliser_NH3_Emission_AllOutputsCorrect(decimal rate_N, decimal emissionFactor, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.Fertiliser_NH3_Emission(rate_N, emissionFactor), 10);
    }

    // Urea_EF_Helper: D5/J5 and zero application/J6 (including background emissions).
    [Theory]
    [InlineData(250, 1.7568490317833465)]
    [InlineData(0, 0.68729370890587305)]
    public void N2O_N_Urea_MatchesWorkbookModel(decimal rate_N, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.N2O_N_Urea(rate_N), 12);
    }

    // CAN_EF_Helper: D5/J5 and zero application/J6; annual rainfall D8 = 1103.62 mm.
    [Theory]
    [InlineData(250, 4.7606992040026741)]
    [InlineData(0, 1.10807260487482)]
    public void N2O_N_Other_MatchesWorkbookModel(decimal rate_N, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.N2O_N_Other(1103.62m, rate_N), 12);
    }

    [Theory]
    [MemberData(nameof(N2O_N_EmissionFactorCases))]
    public void Calculate_N2O_N_EmissionFactor_MatchesWorkbook(FertiliserType fertiliserType, decimal expected)
    {
        Assert.Equal(expected, FertiliserEquations.Calculate_N2O_N_EmissionFactor(250m, 1103.62m, fertiliserType), 12);
    }

    // Urea_EF_Helper J8: transformed additional emissions after removing J6 background.
    [Fact]
    public void Calculate_N2O_N_UreaBasedFertiliser_MatchesWorkbookScaledEmission()
    {
        Assert.Equal(1.0813953003017269m, FertiliserEquations.Calculate_N2O_N_UreaBasedFertiliser(250m), 12);
    }

    // Calcium_Ammonium_Nitrate E26 and E47: applied N times the proportional factor.
    [Fact]
    public void Calculate_N2O_N_NonUreaBasedFertiliser_MatchesWorkbookDirectEmission()
    {
        Assert.Equal(3.7245833431306732m,
            FertiliserEquations.Calculate_N2O_N_NonUreaBasedFertiliser(250m, 0.014898333372522693m), 12);
    }

    [Theory]
    [MemberData(nameof(Monthly_NH3_FactorCases))]
    public void CalculateProportional_NH3_EmissionFactor_MatchesWorkbook(FertiliserType fertiliserType,
        Month month, decimal rate_N, decimal temperature, decimal expected)
    {
        var actual = FertiliserEquations.CalculateProportional_NH3_EmissionFactor(
            rate_N, temperature, true, RainfallEventProbabilities, fertiliserType);

        Assert.True(decimal.Abs(expected - actual) < 0.000000000001m,
            $"{fertiliserType}, {month}: expected {expected}, actual {actual}.");
    }
}