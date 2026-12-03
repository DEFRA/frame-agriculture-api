using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.Test.UnitTests;

/// <summary>
/// Migrated from FLEA.Libraries.Fertiliser.Tests/unit-tests/FertiliserEquationsTests.cs.
/// Original cases, expected results and comparison precision are preserved.
/// </summary>
public class FertiliserEquationsTests
{
    /// <summary>Original data for NO3_N_Leached_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal> NO3_N_LeachedCases => new()
    {
        { 20m, 30m, 6m },
        { 100m, 30m, 30m },
        { 200m, 30m, 60m },
        { 20m, 60m, 12m },
        { 100m, 60m, 60m },
        { 200m, 60m, 120m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(NO3_N_LeachedCases))]
    public void NO3_N_Leached_AllOutputsCorrect(decimal rate_N, decimal fracLeach, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.NO3_N_Leached(rate_N, fracLeach);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>Original data for Base_NH3_EmissionFactor_AllOutputsCorrect.</summary>
    public static TheoryData<FertiliserType, decimal> Base_NH3_EmissionFactorCases => new()
    {
        { FertiliserType.AmmoniumNitrate, 1.8m },
        { FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 45m },
        { FertiliserType.CalciumAmmoniumNitrate, 1.8m },
        { FertiliserType.UreaAmmoniumNitrate, 23m },
        { FertiliserType.Urea, 45m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(Base_NH3_EmissionFactorCases))]
    public void Base_NH3_EmissionFactor_AllOutputsCorrect(FertiliserType fertiliser, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.Base_NH3_EmissionFactor(fertiliser, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>Original data for NH3_EmissionFactorRateModification_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal> NH3_EmissionFactorRateModificationCases => new()
    {
        { 100m, 45m, 37.971m },
        { 20m, 45m, 27.9m },
        { 100m, 23m, 19.4074m },
        { 200m, 23m, 23m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(NH3_EmissionFactorRateModificationCases))]
    public void NH3_EmissionFactorRateModification_AllOutputsCorrect(decimal rate_N, decimal current_NH3_EmissionFactor, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.NH3_EmissionFactorRateModification(rate_N, current_NH3_EmissionFactor, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 2);
    }

    /// <summary>Original data for NH3_EmissionFactorRainfallEventModification_AllOutputsCorrect.</summary>
    public static TheoryData<decimal[], decimal, decimal> NH3_EmissionFactorRainfallEventModificationCases => new()
    {
        { new decimal[] { 0.16m, 0.11m, 0.08m, 0.07m, 0.06m, 0.52m }, 37.971m, 29.959119m },
        { new decimal[] { 0.19m, 0.12m, 0.09m, 0.07m, 0.06m, 0.47m }, 27.9m, 21.204m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(NH3_EmissionFactorRainfallEventModificationCases))]
    public void NH3_EmissionFactorRainfallEventModification_AllOutputsCorrect(decimal[] rainfallEventProbabilities, decimal current_NH3_EmissionFactor, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.NH3_EmissionFactorRainfallEventModification(rainfallEventProbabilities, current_NH3_EmissionFactor, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 5);
    }

    /// <summary>Original data for NH3_EmissionFactorTemperatureModification_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal> NH3_EmissionFactorTemperatureModificationCases => new()
    {
        { 29.959119m, 8.06m, 13.33327208m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(NH3_EmissionFactorTemperatureModificationCases))]
    public void NH3_EmissionFactorTemperatureModification_AllOutputsCorrect(decimal current_NH3_EmissionFactor, decimal temperatureMonth, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.NH3_EmissionFactorTemperatureModification(current_NH3_EmissionFactor, temperatureMonth, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 5);
    }

    /// <summary>Original data for NH3_EmissionFactorSoilModification_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, bool, FertiliserType, decimal> NH3_EmissionFactorSoilModificationCases => new()
    {
        { 13.13153477m, false, FertiliserType.Urea, 13.1315348m },
        { 13.33327208m, false, FertiliserType.AmmoniumSulphate_DiammoniumPhosphate, 13.33327208m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(NH3_EmissionFactorSoilModificationCases))]
    public void NH3_EmissionFactorSoilModification_AllOutputsCorrect(decimal current_NH3_EmissionFactor, bool acidic, FertiliserType fertiliser, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.NH3_EmissionFactorSoilModification(current_NH3_EmissionFactor, acidic, fertiliser, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 5);
    }

    /// <summary>Original data for Fertiliser_NH3_Emission_AllOutputsCorrect.</summary>
    public static TheoryData<decimal, decimal, decimal, decimal> Fertiliser_NH3_EmissionCases => new()
    {
        { 20m, 9.648674517m, 0m, 1.813951m },
        { 100m, 13.13153477m, 0m, 12.34364m },
        { 100m, 29.959119m, 0m, 28.16157m },
    };

    /// <summary>Replays the original fertiliser unit test.</summary>
    [Theory]
    [MemberData(nameof(Fertiliser_NH3_EmissionCases))]
    public void Fertiliser_NH3_Emission_AllOutputsCorrect(decimal rate_N, decimal NH3_EmissionFactor, decimal NH3_ModelCoefficientUncertainty, decimal expectedResult)
    {
        var actualResult = FertiliserEquations.Fertiliser_NH3_Emission(rate_N, NH3_EmissionFactor, NH3_ModelCoefficientUncertainty, FertiliserTestParameters.Create_NH3());

        Assert.Equal(expectedResult, actualResult, 5);
    }
}