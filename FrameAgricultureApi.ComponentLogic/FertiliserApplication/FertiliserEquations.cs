using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Generic;
using FrameAgricultureApi.Core.Lookups;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>
/// Fertiliser equations using decimal inputs and fixed model coefficients.
/// </summary>
public static class FertiliserEquations
{
    /// <summary>
    /// Calculates the workbook's proportional N2O-N factor after background removal and transformation scaling.
    /// Zero total N returns zero because there is no fertiliser application to allocate emissions to.
    /// </summary>
    public static decimal Calculate_N2O_N_EmissionFactor(decimal total_N_Applied, decimal annualAverageRainfall,
        FertiliserType fertiliserType)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(total_N_Applied);
        ArgumentOutOfRangeException.ThrowIfNegative(annualAverageRainfall);
        if (!Enum.IsDefined(fertiliserType) || fertiliserType == FertiliserType.Unfertilised)
        {
            throw new ArgumentOutOfRangeException(nameof(fertiliserType), fertiliserType, "Unsupported fertiliser type.");
        }

        if (total_N_Applied == 0m)
        {
            return 0m;
        }

        var emissions = fertiliserType is FertiliserType.Urea or FertiliserType.UreaAmmoniumNitrate
            ? Calculate_N2O_N_UreaBasedFertiliser(total_N_Applied)
            : (N2O_N_Other(annualAverageRainfall, total_N_Applied) - N2O_N_Other(annualAverageRainfall))
                * FertiliserEquationParameters.n20N_Other_logNormalTransformScalar;

        return emissions / total_N_Applied;
    }

    /// <summary>
    /// Calculates the workbook's monthly NH3 factor as a proportion.
    /// The helper sheets replace the factor with 1.8% when soil is not alkaline or the fertiliser is
    /// ammonium sulphate/diammonium phosphate. The final helper factor excludes the emission scalar of 0.94.
    /// </summary>
    public static decimal CalculateProportional_NH3_EmissionFactor(decimal rate_N, decimal monthlyTemperature,
        bool alkalineSoil, decimal[] rainfallEventProbabilities, FertiliserType fertiliserType)
    {
        var percentageFactor = !alkalineSoil || fertiliserType == FertiliserType.AmmoniumSulphate_DiammoniumPhosphate
            ? FertiliserEquationParameters.NH3_AcidicSoilEmissionFactor
            : CalculateFertiliser_NH3_EmissionFactor(rate_N, monthlyTemperature, false,
                rainfallEventProbabilities, fertiliserType);

        return percentageFactor * CalculationConstants.PercentageToProportion;
    }

    /// <summary>
    /// Returns the combined fertiliser mitigation multipliers for the selected methods and lookup identifiers.
    /// </summary>
    /// <param name="mitigationMethods">Selected mitigation method identifiers.</param>
    /// <param name="component">Component lookup identifier.</param>
    /// <param name="source">Fertiliser source lookup identifier.</param>
    /// <param name="state">Organic matter state lookup identifier.</param>
    /// <param name="organicMatterType">Organic matter type lookup identifier.</param>
    /// <returns>Combined N2O, NH3 and leaching multipliers.</returns>
    public static FertiliserApplicationMitigatedEmissionsFertiliserRequestMitigationFactors CalculateMitigationMethodMultiplier(
        List<int> mitigationMethods, int component, int source, int state, int organicMatterType)
    {
        throw new NotImplementedException();
    }

    /// <summary>Calculates kg NO3-N leached using a percentage leaching factor.</summary>
    public static decimal NO3_N_Leached(decimal rate_N, decimal fracLeach)
    {
        return GenericEquations.EmissionPercentageFactor(rate_N, fracLeach);
    }

    /// <summary>
    /// Calculates kg N2O-N from the urea model, including background emissions.
    /// Evaluate at zero application rate to obtain the background value.
    /// </summary>
    public static decimal N2O_N_Urea(decimal rate_N = 0m)
    {
        var exponent = FertiliserEquationParameters.n2ON_Urea_Parameter_1
            + FertiliserEquationParameters.n2ON_Urea_Parameter_2 * rate_N;
        return (decimal)Math.Exp((double)exponent) - FertiliserEquationParameters.n2ON_Urea_Parameter_3;
    }

    /// <summary>
    /// Calculates kg N2O-N from the non-urea model, including background emissions.
    /// Annual rainfall is in mm and the N application rate is in kg/ha.
    /// </summary>
    public static decimal N2O_N_Other(decimal annualAverageRainfall,
        decimal rate_N = 0m)
    {
        var scaledRainfall = Math.Min(annualAverageRainfall, FertiliserEquationParameters.n2ON_Other_Parameter_MaxRainfall)
            / FertiliserEquationParameters.n2ON_Other_Parameter_Divisor;
        var exponent = FertiliserEquationParameters.n2ON_Other_Parameter_1
            + FertiliserEquationParameters.n2ON_Other_Parameter_2 * scaledRainfall
            - FertiliserEquationParameters.n2ON_Other_Parameter_3 * rate_N
            + FertiliserEquationParameters.n2ON_Other_Parameter_4 * scaledRainfall * rate_N;
        return (decimal)Math.Exp((double)exponent) - FertiliserEquationParameters.n2ON_Other_Parameter_5;
    }

    /// <summary>Returns the base NH3 emission factor as a percentage for a supported fertiliser type.</summary>
    public static decimal Base_NH3_EmissionFactor(FertiliserType fertiliser)
    {
        decimal retVal;

        switch (fertiliser)
        {
            case FertiliserType.Urea:
            case FertiliserType.AmmoniumSulphate_DiammoniumPhosphate:
                retVal = FertiliserEquationParameters.baseAmmoniaEF_Urea;
                break;

            case FertiliserType.UreaAmmoniumNitrate:
                retVal = FertiliserEquationParameters.baseAmmoniaEF_UAN;
                break;

            case FertiliserType.AmmoniumNitrate:
            case FertiliserType.CalciumAmmoniumNitrate:
            case FertiliserType.Other_N_IncludingCompoundBlends:
                retVal = FertiliserEquationParameters.baseAmmoniaED_Other;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(fertiliser), fertiliser, "Unsupported fertiliser type.");
        }

        return retVal;
    }

    /// <summary>Returns the NH3 emission factor modified by the N application rate (kg/ha).</summary>
    public static decimal NH3_EmissionFactorRateModification(decimal rate_N, decimal current_NH3_EmissionFactor)
    {
        if (rate_N < FertiliserEquationParameters.NH3_MinimumRate)
        {
            return current_NH3_EmissionFactor * FertiliserEquationParameters.fertiliserRateAmmoniaEFModifier_1;
        }

        if (rate_N <= FertiliserEquationParameters.NH3_MaximumRate)
        {
            return current_NH3_EmissionFactor * ((rate_N * FertiliserEquationParameters.fertiliserRateAmmoniaEFModifier_3_Multiplier) + FertiliserEquationParameters.fertiliserRateAmmoniaEFModifier_3_Constant);
        }

        return current_NH3_EmissionFactor;
    }

    /// <summary>
    /// Returns the NH3 emission factor modified by rainfall-event probabilities (proportions).
    /// The array must contain probabilities for days 1 to 6 after application.
    /// </summary>
    public static decimal NH3_EmissionFactorRainfallEventModification(decimal[] rainfallEventProbabilities,
        decimal current_NH3_EmissionFactor)
    {
        ArgumentNullException.ThrowIfNull(rainfallEventProbabilities);
        if (rainfallEventProbabilities.Length != 6)
        {
            throw new ArgumentException("Rainfall probabilities must contain six daily values.", nameof(rainfallEventProbabilities));
        }

        var eventMultiplier = HelperFunctions.SumProduct(rainfallEventProbabilities, FertiliserEquationParameters.rainfallEventMultipliers);
        return current_NH3_EmissionFactor * eventMultiplier;
    }

    /// <summary>Returns the NH3 emission factor modified by monthly mean temperature in degrees Celsius.</summary>
    public static decimal NH3_EmissionFactorTemperatureModification(decimal current_NH3_EmissionFactor,
        decimal temperatureMonth)
    {
        var exponent = FertiliserEquationParameters.AmmoniaEF_TemperatureDifferenceMultiplier
            * (temperatureMonth - FertiliserEquationParameters.constantUKAverageAirTemperature);
        var multiplier = FertiliserEquationParameters.AmmoniaEF_Temperature_FixedParameters[2] * (decimal)Math.Exp((double)exponent);
        return current_NH3_EmissionFactor * Math.Max(FertiliserEquationParameters.AmmoniaEF_Temperature_FixedParameters[0],
            Math.Min(FertiliserEquationParameters.AmmoniaEF_Temperature_FixedParameters[1], multiplier));
    }

    /// <summary>Replaces the NH3 factor for ammonium sulphate/diammonium phosphate on acidic soil.</summary>
    public static decimal NH3_EmissionFactorSoilModification(decimal current_NH3_EmissionFactor, bool acidicSoil,
        FertiliserType fertiliser)
    {
        return fertiliser == FertiliserType.AmmoniumSulphate_DiammoniumPhosphate && acidicSoil
            ? FertiliserEquationParameters.NH3_AcidicSoilEmissionFactor
            : current_NH3_EmissionFactor;
    }

    /// <summary>
    /// Calculates kg NH3-N emitted. The factor is a percentage.
    /// The adjusted factor is limited to 0 to 100 percent.
    /// </summary>
    public static decimal Fertiliser_NH3_Emission(decimal rate_N, decimal NH3_EmissionFactor)
    {
        return Math.Min(CalculationConstants.FullPercentage,
            Math.Max(0m, NH3_EmissionFactor * FertiliserEquationParameters.NH3_EmissionFactorScalar))
            * rate_N;
    }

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
        var withFertiliser = N2O_N_Urea(rate_N);
        var withoutFertiliser = N2O_N_Urea(0m);

        return (withFertiliser - withoutFertiliser) * FertiliserEquationParameters.n20N_Urea_logNormalTransformScalar;
    }

    /// <summary>Calculates kg N2O-N from non-urea fertilisers after removing background emissions.</summary>
    public static decimal Calculate_N2O_N_NonUreaBasedFertiliser(decimal rate_N, decimal EmissionFactor_N2O_N)
    {
        return rate_N * EmissionFactor_N2O_N;
    }

    /// <summary>
    /// Calculates the NH3 emission factor as a percentage of N applied.
    /// Applies rate, rainfall, temperature and soil modifiers in legacy order.
    /// </summary>
    public static decimal CalculateFertiliser_NH3_EmissionFactor(decimal rate_N, decimal temperatureMonth,
        bool acidicSoil, decimal[] rainfallEventProbabilities, FertiliserType fertiliser)
    {
        var currentEmissionFactor = Base_NH3_EmissionFactor(fertiliser);

        switch (fertiliser)
        {
            case FertiliserType.Urea:
            case FertiliserType.UreaAmmoniumNitrate:
            case FertiliserType.AmmoniumSulphate_DiammoniumPhosphate:
                currentEmissionFactor = NH3_EmissionFactorRateModification(rate_N, currentEmissionFactor);
                currentEmissionFactor = NH3_EmissionFactorRainfallEventModification(rainfallEventProbabilities, currentEmissionFactor);
                currentEmissionFactor = NH3_EmissionFactorTemperatureModification(currentEmissionFactor, temperatureMonth);
                currentEmissionFactor = NH3_EmissionFactorSoilModification(currentEmissionFactor, acidicSoil, fertiliser);
                break;
        }

        return currentEmissionFactor;
    }
}