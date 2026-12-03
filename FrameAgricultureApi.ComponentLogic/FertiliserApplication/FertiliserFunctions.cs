using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>Fertiliser calculations composed from the individual emission equations.</summary>
public static class FertiliserFunctions
{
    /// <summary>Calculates kg N2O-N from urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_UreaBasedFertiliser(decimal rate_N,
        FertiliserUrea_N2O_N_Parameters parameters, decimal uncertainty = 0m)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Urea(parameters, rate_N, uncertainty);
        var withoutFertiliser = FertiliserEquations.N2O_N_Urea(parameters, 0m, uncertainty);

        return (withFertiliser - withoutFertiliser) * parameters.LogNormalTransformScalar;
    }

    /// <summary>Calculates kg N2O-N from non-urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_NonUreaBasedFertiliser(decimal rate_N, decimal annualAverageRainfall,
        FertiliserOther_N2O_N_Parameters parameters, decimal uncertainty = 0m)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, parameters, rate_N, uncertainty);
        var withoutFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, parameters, 0m, uncertainty);

        return (withFertiliser - withoutFertiliser) * parameters.LogNormalTransformScalar;
    }

    /// <summary>
    /// Calculates the NH3 emission factor as a percentage of N applied, before model uncertainty.
    /// Applies rate, rainfall, temperature and soil modifiers in legacy order.
    /// </summary>
    public static decimal CalculateFertiliser_NH3_EmissionFactor(decimal rate_N, decimal temperatureMonth,
        bool acidicSoil, decimal[] rainfallEventProbabilities, FertiliserType fertiliser, Fertiliser_NH3_Parameters parameters)
    {
        var currentEmissionFactor = FertiliserEquations.Base_NH3_EmissionFactor(fertiliser, parameters);

        switch (fertiliser)
        {
            case FertiliserType.Urea:
            case FertiliserType.UreaAmmoniumNitrate:
            case FertiliserType.AmmoniumSulphate_DiammoniumPhosphate:
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorRateModification(rate_N, currentEmissionFactor, parameters);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorRainfallEventModification(rainfallEventProbabilities, currentEmissionFactor, parameters);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorTemperatureModification(currentEmissionFactor, temperatureMonth, parameters);
                currentEmissionFactor = FertiliserEquations.NH3_EmissionFactorSoilModification(currentEmissionFactor, acidicSoil, fertiliser, parameters);
                break;
        }

        return currentEmissionFactor;
    }
}