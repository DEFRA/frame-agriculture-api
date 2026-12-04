using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>Fertiliser calculations composed from the individual emission equations.</summary>
public static class FertiliserFunctions
{
    /// <summary>Calculates kg N2O-N from urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_UreaBasedFertiliser(decimal rate_N, decimal uncertainty = 0m)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Urea(rate_N, uncertainty);
        var withoutFertiliser = FertiliserEquations.N2O_N_Urea(0m, uncertainty);

        return (withFertiliser - withoutFertiliser) * FertiliserEquationParameters.n20N_Urea_logNormalTransformScalar;
    }

    /// <summary>Calculates kg N2O-N from non-urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_NonUreaBasedFertiliser(decimal rate_N, decimal annualAverageRainfall,
        decimal uncertainty = 0m)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, rate_N, uncertainty);
        var withoutFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, 0m, uncertainty);

        return (withFertiliser - withoutFertiliser) * FertiliserEquationParameters.n20N_Other_logNormalTransformScalar;
    }

    /// <summary>
    /// Calculates the NH3 emission factor as a percentage of N applied, before model uncertainty.
    /// Applies rate, rainfall, temperature and soil modifiers in legacy order.
    /// </summary>
    public static decimal CalculateFertiliser_NH3_EmissionFactor(decimal rate_N, decimal temperatureMonth,
        bool acidicSoil, decimal[] rainfallEventProbabilities, FertiliserType fertiliser)
    {
        var currentEmissionFactor = FertiliserEquations.Base_NH3_EmissionFactor(fertiliser);

        switch (fertiliser)
        {
            case FertiliserType.Urea:
            case FertiliserType.UreaAmmoniumNitrate:
            case FertiliserType.AmmoniumSulphate_DiammoniumPhosphate:
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorRateModification(rate_N, currentEmissionFactor);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorRainfallEventModification(rainfallEventProbabilities, currentEmissionFactor);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorTemperatureModification(currentEmissionFactor, temperatureMonth);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorSoilModification(currentEmissionFactor, acidicSoil, fertiliser);
                break;
        }

        return currentEmissionFactor;
    }
}