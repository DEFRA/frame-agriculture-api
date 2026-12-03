namespace FrameAgricultureApi.Core.Inputs;

/// <summary>
/// Urea N2O-N model parameters supplied by the caller from database lookups.
/// No legacy coefficient values are defaulted here.
/// </summary>
public class FertiliserUrea_N2O_N_Parameters
{
    /// <summary>Intercept of the exponential model.</summary>
    public required decimal Intercept { get; set; }
    /// <summary>Multiplier for the N application rate.</summary>
    public required decimal RateMultiplier { get; set; }
    /// <summary>Value subtracted from the exponential result.</summary>
    public required decimal Subtractor { get; set; }
    /// <summary>Scalar reversing the log-normal transformation.</summary>
    public required decimal LogNormalTransformScalar { get; set; }
}

/// <summary>
/// Non-urea N2O-N model parameters supplied by the caller from database lookups.
/// </summary>
public class FertiliserOther_N2O_N_Parameters
{
    /// <summary>Intercept of the exponential model.</summary>
    public required decimal Intercept { get; set; }
    /// <summary>Multiplier for scaled rainfall.</summary>
    public required decimal RainfallMultiplier { get; set; }
    /// <summary>Upper limit for annual rainfall in mm.</summary>
    public required decimal MaximumRainfall { get; set; }
    /// <summary>Divisor used to scale rainfall.</summary>
    public required decimal RainfallDivisor { get; set; }
    /// <summary>Multiplier subtracted for the N application rate.</summary>
    public required decimal RateMultiplier { get; set; }
    /// <summary>Multiplier for the product of scaled rainfall and N application rate.</summary>
    public required decimal RainfallRateMultiplier { get; set; }
    /// <summary>Value subtracted from the exponential result.</summary>
    public required decimal Subtractor { get; set; }
    /// <summary>Scalar reversing the log-normal transformation.</summary>
    public required decimal LogNormalTransformScalar { get; set; }
}

/// <summary>
/// NH3 emission factor parameters supplied by the caller from database lookups.
/// Emission factors are percentages; rainfall probabilities are proportions.
/// </summary>
public class Fertiliser_NH3_Parameters
{
    /// <summary>Base factor for urea and ammonium sulphate/diammonium phosphate.</summary>
    public required decimal UreaBaseEmissionFactor { get; set; }
    /// <summary>Base factor for urea ammonium nitrate.</summary>
    public required decimal UreaAmmoniumNitrateBaseEmissionFactor { get; set; }
    /// <summary>Base factor for other N fertilisers.</summary>
    public required decimal OtherBaseEmissionFactor { get; set; }
    /// <summary>N application rate below which the low-rate multiplier applies (kg/ha).</summary>
    public required decimal MinimumRate { get; set; }
    /// <summary>N application rate above which no rate modification applies (kg/ha).</summary>
    public required decimal MaximumRate { get; set; }
    /// <summary>Multiplier for rates below the minimum.</summary>
    public required decimal LowRateMultiplier { get; set; }
    /// <summary>Slope of the rate modifier between the minimum and maximum rates.</summary>
    public required decimal RateMultiplier { get; set; }
    /// <summary>Intercept of the rate modifier between the minimum and maximum rates.</summary>
    public required decimal RateIntercept { get; set; }
    /// <summary>Rainfall-event multipliers for days 1 to 6 after application.</summary>
    public required decimal[] RainfallEventMultipliers { get; set; }
    /// <summary>Lower limit for the temperature modifier.</summary>
    public required decimal MinimumTemperatureMultiplier { get; set; }
    /// <summary>Upper limit for the temperature modifier.</summary>
    public required decimal MaximumTemperatureMultiplier { get; set; }
    /// <summary>Multiplier for the temperature exponential result.</summary>
    public required decimal TemperatureScalar { get; set; }
    /// <summary>Multiplier for the difference from average air temperature.</summary>
    public required decimal TemperatureDifferenceMultiplier { get; set; }
    /// <summary>Reference UK average air temperature in degrees Celsius.</summary>
    public required decimal AverageAirTemperature { get; set; }
    /// <summary>Replacement factor for ammonium sulphate/diammonium phosphate on acidic soil.</summary>
    public required decimal AcidicSoilEmissionFactor { get; set; }
    /// <summary>Multiplier applied to the final factor before adding model uncertainty.</summary>
    public required decimal EmissionFactorScalar { get; set; }
}