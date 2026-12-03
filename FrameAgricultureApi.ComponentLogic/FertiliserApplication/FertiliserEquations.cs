using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Generic;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>
/// Fertiliser equations using decimal inputs and caller-supplied model parameters.
/// </summary>
public static class FertiliserEquations
{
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
    public static decimal N2O_N_Urea(FertiliserUrea_N2O_N_Parameters parameters,
        decimal rate_N = 0m, decimal N2O_N_ModelCoefficientUncertainty = 0m)
    {
        var exponent = parameters.Intercept + parameters.RateMultiplier * rate_N + N2O_N_ModelCoefficientUncertainty;
        // Math.Exp has no decimal overload; all surrounding arithmetic remains decimal.
        return (decimal)Math.Exp((double)exponent) - parameters.Subtractor;
    }

    /// <summary>
    /// Calculates kg N2O-N from the non-urea model, including background emissions.
    /// Annual rainfall is in mm and the N application rate is in kg/ha.
    /// </summary>
    public static decimal N2O_N_Other(decimal annualAverageRainfall, FertiliserOther_N2O_N_Parameters parameters,
        decimal rate_N = 0m, decimal N2O_N_ModelCoefficientUncertainty = 0m)
    {
        var scaledRainfall = Math.Min(annualAverageRainfall, parameters.MaximumRainfall) / parameters.RainfallDivisor;
        var exponent = parameters.Intercept + parameters.RainfallMultiplier * scaledRainfall
            - parameters.RateMultiplier * rate_N + parameters.RainfallRateMultiplier * scaledRainfall * rate_N
            + N2O_N_ModelCoefficientUncertainty;
        return (decimal)Math.Exp((double)exponent) - parameters.Subtractor;
    }

    /// <summary>Returns the base NH3 emission factor as a percentage for a supported fertiliser type.</summary>
    public static decimal Base_NH3_EmissionFactor(FertiliserType fertiliser, Fertiliser_NH3_Parameters parameters)
    {
        return fertiliser switch
        {
            FertiliserType.Urea or FertiliserType.AmmoniumSulphate_DiammoniumPhosphate => parameters.UreaBaseEmissionFactor,
            FertiliserType.UreaAmmoniumNitrate => parameters.UreaAmmoniumNitrateBaseEmissionFactor,
            FertiliserType.AmmoniumNitrate or FertiliserType.CalciumAmmoniumNitrate
                or FertiliserType.Other_N_IncludingCompoundBlends => parameters.OtherBaseEmissionFactor,
            _ => throw new ArgumentOutOfRangeException(nameof(fertiliser), fertiliser, "Unsupported fertiliser type.")
        };
    }

    /// <summary>Returns the NH3 emission factor modified by the N application rate (kg/ha).</summary>
    public static decimal NH3_EmissionFactorRateModification(decimal rate_N, decimal current_NH3_EmissionFactor,
        Fertiliser_NH3_Parameters parameters)
    {
        if (rate_N < parameters.MinimumRate)
        {
            return current_NH3_EmissionFactor * parameters.LowRateMultiplier;
        }

        if (rate_N <= parameters.MaximumRate)
        {
            return current_NH3_EmissionFactor * (rate_N * parameters.RateMultiplier + parameters.RateIntercept);
        }

        return current_NH3_EmissionFactor;
    }

    /// <summary>
    /// Returns the NH3 emission factor modified by rainfall-event probabilities (proportions).
    /// Both arrays must contain corresponding values for days 1 to 6 after application.
    /// </summary>
    public static decimal NH3_EmissionFactorRainfallEventModification(decimal[] rainfallEventProbabilities,
        decimal current_NH3_EmissionFactor, Fertiliser_NH3_Parameters parameters)
    {
        ArgumentNullException.ThrowIfNull(rainfallEventProbabilities);
        ArgumentNullException.ThrowIfNull(parameters.RainfallEventMultipliers);
        if (rainfallEventProbabilities.Length != 6 || parameters.RainfallEventMultipliers.Length != 6)
        {
            throw new ArgumentException("Rainfall probabilities and multipliers must each contain six daily values.");
        }

        var eventMultiplier = 0m;
        for (var i = 0; i < rainfallEventProbabilities.Length; i++)
        {
            eventMultiplier += rainfallEventProbabilities[i] * parameters.RainfallEventMultipliers[i];
        }

        return current_NH3_EmissionFactor * eventMultiplier;
    }

    /// <summary>Returns the NH3 emission factor modified by monthly mean temperature in degrees Celsius.</summary>
    public static decimal NH3_EmissionFactorTemperatureModification(decimal current_NH3_EmissionFactor,
        decimal temperatureMonth, Fertiliser_NH3_Parameters parameters)
    {
        var exponent = parameters.TemperatureDifferenceMultiplier * (temperatureMonth - parameters.AverageAirTemperature);
        var multiplier = parameters.TemperatureScalar * (decimal)Math.Exp((double)exponent);
        return current_NH3_EmissionFactor * Math.Max(parameters.MinimumTemperatureMultiplier,
            Math.Min(parameters.MaximumTemperatureMultiplier, multiplier));
    }

    /// <summary>Replaces the NH3 factor for ammonium sulphate/diammonium phosphate on acidic soil.</summary>
    public static decimal NH3_EmissionFactorSoilModification(decimal current_NH3_EmissionFactor, bool acidicSoil,
        FertiliserType fertiliser, Fertiliser_NH3_Parameters parameters)
    {
        return fertiliser == FertiliserType.AmmoniumSulphate_DiammoniumPhosphate && acidicSoil
            ? parameters.AcidicSoilEmissionFactor
            : current_NH3_EmissionFactor;
    }

    /// <summary>
    /// Calculates kg NH3-N emitted. The factor is a percentage and uncertainty is additive in percentage points.
    /// The adjusted factor is limited to 0 to 100 percent.
    /// </summary>
    public static decimal Fertiliser_NH3_Emission(decimal rate_N, decimal NH3_EmissionFactor,
        decimal NH3_ModelCoefficientUncertainty, Fertiliser_NH3_Parameters parameters)
    {
        return Math.Min(CalculationConstants.FullPercentage,
            Math.Max(0m, NH3_EmissionFactor * parameters.EmissionFactorScalar + NH3_ModelCoefficientUncertainty))
            * CalculationConstants.PercentageToProportion * rate_N;
    }
}