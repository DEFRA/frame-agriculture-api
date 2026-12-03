using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Test.UnitTests;

/// <summary>
/// Migrated from FLEA.Libraries.Fertiliser.Tests/unit-tests/FertiliserFunctionsTests.cs.
/// Original cases, expected results and comparison precision are preserved.
/// </summary>
public class FertiliserFunctionsTests
{
    /// <summary>Original data for Calculate_N2O_N_UreaBasedFertiliser_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal> Calculate_N2O_N_UreaBasedFertiliserCases => new()
    {
        { 20m, 0m, 0.072222637m },
        { 100m, 0m, 0.384073136m },
        { 200m, 0m, 0.831106392m },
        { 20m, 0.5m, 0.119074998m },
        { 100m, 0.5m, 0.633229548m },
        { 200m, 0.5m, 1.370262787m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(Calculate_N2O_N_UreaBasedFertiliserCases))]
    public void Calculate_N2O_N_UreaBasedFertiliser_AllOutputsCorrect(decimal rate_N, decimal uncertainty, decimal expectedResult)
    {
        var actualResult = FertiliserFunctions.Calculate_N2O_N_UreaBasedFertiliser(rate_N, FertiliserTestParameters.CreateUrea_N2O_N(), uncertainty);

        Assert.Equal(expectedResult, actualResult, 5);
    }

    /// <summary>Original data for Calculate_N2O_N_NonUreaBasedFertiliser_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal, decimal> Calculate_N2O_N_NonUreaBasedFertiliserCases => new()
    {
        { 20m, 867.08m, 0m, 0.136876559m },
        { 100m, 867.08m, 0m, 0.76215421m },
        { 200m, 867.08m, 0m, 1.752799457m },
        { 20m, 991.93m, 0m, 0.16674047m },
        { 100m, 991.93m, 0m, 0.944488584m },
        { 200m, 991.93m, 0m, 2.222937023m },
        { 20m, 991.93m, 0.5m, 0.274909m },
        { 100m, 991.93m, 0.5m, 1.557198m },
        { 200m, 991.93m, 0.5m, 3.665004m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(Calculate_N2O_N_NonUreaBasedFertiliserCases))]
    public void Calculate_N2O_N_NonUreaBasedFertiliser_AllOutputsCorrect(decimal rate_N, decimal annualAverageRainfall, decimal uncertainty, decimal expectedResult)
    {
        var actualResult = FertiliserFunctions.Calculate_N2O_N_NonUreaBasedFertiliser(rate_N, annualAverageRainfall, FertiliserTestParameters.CreateOther_N2O_N(), uncertainty);

        Assert.Equal(expectedResult, actualResult, 5);
    }

    /// <summary>Original data for CalculateFertiliser_NH3_EmissionFactor_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, bool, decimal[], FertiliserType, decimal> CalculateFertiliser_NH3_EmissionFactorCases => new()
    {
        { 20m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 100m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 200m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 20m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 8.903394m },
        { 100m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 12.117232m },
        { 200m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 14.3603129m },
        { 20m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 4.55062359m },
        { 100m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 6.193251911m },
        { 200m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 7.339715468m },
        { 20m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 4.55062359m },
        { 100m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 6.193251911m },
        { 200m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 7.339715468m },
        { 20m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 8.90339398m },
        { 100m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 12.117232m },
        { 200m, 7.37m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 14.36031287m },
        { 20m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 8.90339398m },
        { 100m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 12.117232m },
        { 200m, 7.37m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 14.36031287m },
        { 20m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 100m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 200m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 20m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 9.7969053m },
        { 100m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 13.3332708m },
        { 200m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 15.80146016m },
        { 20m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 5.007307154m },
        { 100m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 6.81478351m },
        { 200m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 8.076301861m },
        { 20m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 5.007307154m },
        { 100m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 6.81478351m },
        { 200m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 8.076301861m },
        { 20m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 9.7969053m },
        { 100m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 13.33327208m },
        { 200m, 8.06m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 15.80146016m },
        { 20m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 9.7969053m },
        { 100m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 13.33327208m },
        { 200m, 8.06m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 15.80146016m },
        { 20m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 100m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 200m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumNitrate, 1.8m },
        { 20m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 100m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 200m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 1.8m },
        { 20m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 22.0131m },
        { 100m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 29.959119m },
        { 200m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 35.505m },
        { 20m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 100m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 200m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { 20m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 11.25114m },
        { 100m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 15.3124386m },
        { 200m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 18.147m },
        { 20m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 11.25114m },
        { 100m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 15.3124386m },
        { 200m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.UreaAmmoniumNitrate, 18.147m },
        { 20m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 22.0131m },
        { 100m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 29.959119m },
        { 200m, 60.69m, true, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 35.505m },
        { 20m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 22.0131m },
        { 100m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 29.959119m },
        { 200m, 60.69m, false, new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, FertiliserType.Urea, 35.505m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(CalculateFertiliser_NH3_EmissionFactorCases))]
    public void CalculateFertiliser_NH3_EmissionFactor_AllOutputsCorrect(decimal rate_N, decimal temperatureMonth, bool acidicSoil, decimal[] rainfallEventProbabilities, FertiliserType fertiliser, decimal expectedResult)
    {
        var actualResult = FertiliserFunctions.CalculateFertiliser_NH3_EmissionFactor(rate_N, temperatureMonth, acidicSoil, rainfallEventProbabilities, fertiliser, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 5);
    }
}