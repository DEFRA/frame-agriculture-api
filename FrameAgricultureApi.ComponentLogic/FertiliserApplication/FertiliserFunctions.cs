using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>Fertiliser calculations composed from the individual emission equations.</summary>
public static class FertiliserFunctions
{
    /// <summary>
    /// Resolves reduction percentages for the selected methods and multiplies their remaining-emissions factors.
    /// An empty method list returns a multiplier of one for every output.
    /// </summary>
    public static MitigationReductionFactor CalculateMitigation(List<MitigationMethod> methods, ComponentType component,
        FertiliserType fertiliserType, IFertiliserMitigationLookup lookup)
    {
        ArgumentNullException.ThrowIfNull(methods);
        ArgumentNullException.ThrowIfNull(lookup);

        var factors = new MitigationReductionFactor
        {
            NH3_ReductionFactor = 1m,
            LeachingReductionFactor = 1m,
            CH4_ReductionFactor = 1m,
            MineralisationReductionFactor = 1m,
            N2O_ReductionFactor = 1m
        };

        foreach (var method in methods)
        {
            var reductions = lookup.GetReductionFactors(component, fertiliserType, method);
            factors.NH3_ReductionFactor *= (CalculationConstants.FullPercentage - reductions.NH3_ReductionFactor) * CalculationConstants.PercentageToProportion;
            factors.LeachingReductionFactor *= (CalculationConstants.FullPercentage - reductions.LeachingReductionFactor) * CalculationConstants.PercentageToProportion;
            factors.CH4_ReductionFactor *= (CalculationConstants.FullPercentage - reductions.CH4_ReductionFactor) * CalculationConstants.PercentageToProportion;
            factors.MineralisationReductionFactor *= (CalculationConstants.FullPercentage - reductions.MineralisationReductionFactor) * CalculationConstants.PercentageToProportion;
            factors.N2O_ReductionFactor *= (CalculationConstants.FullPercentage - reductions.N2O_ReductionFactor) * CalculationConstants.PercentageToProportion;
        }

        return factors;
    }

    /// <summary>Calculates kg N2O-N from urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_UreaBasedFertiliser(decimal rate_N)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Urea(rate_N);
        var withoutFertiliser = FertiliserEquations.N2O_N_Urea(0m);

        return (withFertiliser - withoutFertiliser) * FertiliserEquationParameters.n20N_Urea_logNormalTransformScalar;
    }

    /// <summary>Calculates kg N2O-N from non-urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_NonUreaBasedFertiliser(decimal rate_N, decimal annualAverageRainfall)
    {
        var withFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, rate_N);
        var withoutFertiliser = FertiliserEquations.N2O_N_Other(annualAverageRainfall, 0m);

        return (withFertiliser - withoutFertiliser) * FertiliserEquationParameters.n20N_Other_logNormalTransformScalar;
    }

    /// <summary>
    /// Calculates the NH3 emission factor as a percentage of N applied.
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