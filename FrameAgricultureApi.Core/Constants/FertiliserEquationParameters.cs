namespace FrameAgricultureApi.Core.Constants;

/// <summary>
/// Fixed model coefficients for fertiliser application emission calculations.
/// Lookup values, including FracLeach, are resolved separately.
/// </summary>
public static class FertiliserEquationParameters
{
    /// <summary>Minimum N application rate for the linear NH3 rate modifier (kg/ha).</summary>
    public const decimal NH3_MinimumRate = 30m;
    /// <summary>Maximum N application rate for the linear NH3 rate modifier (kg/ha).</summary>
    public const decimal NH3_MaximumRate = 150m;
    /// <summary>NH3 factor for ammonium sulphate/diammonium phosphate on acidic soil.</summary>
    public const decimal NH3_AcidicSoilEmissionFactor = 1.8m;
    /// <summary>Multiplier applied to the final NH3 factor before adding model uncertainty.</summary>
    public const decimal NH3_EmissionFactorScalar = 0.94m;

    /// <summary>
    /// The fracLeach coefficient
    /// </summary>
    public static readonly decimal fracLeach;

    //N2ON from urea fertiliser
    /// <summary>
    /// Parameter 1 of the equation to calculate N2O-N emissions from urea fertilisers
    /// </summary>
    public static readonly decimal n2ON_Urea_Parameter_1 = 0.8404m;               //Constant
    /// <summary>
    /// Parameter 2 of the equation to calculate N2O-N emissions from urea fertilisers
    /// </summary>
    public static readonly decimal n2ON_Urea_Parameter_2 = 0.001518m;             //Rate multiplier
    /// <summary>
    /// Parameter 3 of the equation to calculate N2O-N emissions from urea fertilisers
    /// </summary>
    public static readonly decimal n2ON_Urea_Parameter_3 = 1.63m;                //subtractor
    /// <summary>
    /// log normal transformation scalar for calculation of N2O-N emissions from urea fertilisers
    /// </summary>
    public static readonly decimal n20N_Urea_logNormalTransformScalar = 1.01107m; //Scalar

    //N2ON from other fertilisers
    /// <summary>
    /// Parameter 1 of the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_1 = 0.570m;               //Constant
    /// <summary>
    /// Parameter 2 of the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_2 = 0.3962m;              //Rainfall multiplier
    /// <summary>
    /// Maximum rainfall used in the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_MaxRainfall = 1300.0m;    //maximum rainfall
    /// <summary>
    ///Divisor for rainfall used in the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_Divisor = 1000.0m;        //Rainfall divisor
    /// <summary>
    /// Parameter 3 of the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_3 = 0.00019420m;           //Fertiliser rate multiplier
    /// <summary>
    /// Parameter 4 of the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_4 = 0.0032480m;           //Rainfall by Fertiliser rate multiplier
    /// <summary>
    /// Parameter 5 of the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n2ON_Other_Parameter_5 = 1.63m;                 //Subtractor
    /// <summary>
    /// log normal transformation scalar for the equation to calculate N2O-N emissions from non-ureaFertilisers
    /// </summary>
    public static readonly decimal n20N_Other_logNormalTransformScalar = 1.0197m; //Scalar

    //base ammonia EF
    /// <summary>
    /// Base ammonia emission factor for urea
    /// </summary>
    public static readonly decimal baseAmmoniaEF_Urea = 45.0m;
    /// <summary>
    /// base ammonia emission factor for urea ammonium nitrate
    /// </summary>
    public static readonly decimal baseAmmoniaEF_UAN = 23.0m;
    /// <summary>
    /// base ammonia emission factor for other N fertiliser
    /// </summary>
    public static readonly decimal baseAmmoniaED_Other = 1.8m;

    //Ammonia EF fertiliser rate modification
    /// <summary>
    /// Parameter 1 for equation to modify ammonia emission factor by rate of fertiliser applied
    /// </summary>
    public static readonly decimal fertiliserRateAmmoniaEFModifier_1 = 0.62m;
    /// <summary>
    /// Parameter 2 for equation to modify ammonia emission factor by rate of fertiliser applied
    /// </summary>
    public static readonly decimal fertiliserRateAmmoniaEFModifier_2 = 1.0m;
    /// <summary>
    /// Parameter 3 for equation to modify ammonia emission factor by rate of fertiliser applied
    /// </summary>
    public static readonly decimal fertiliserRateAmmoniaEFModifier_3_Multiplier = 0.0032m;
    /// <summary>
    /// Parameter 4 for equation to modify ammonia emission factor by rate of fertiliser applied
    /// </summary>
    public static readonly decimal fertiliserRateAmmoniaEFModifier_3_Constant = 0.5238m;

    //Ammonia EF rainfall event modification
    /// <summary>
    /// Multipliers for ammonia emission factor base on probability of a rainfall event in the 6 days following application
    /// </summary>
    public static readonly decimal[] rainfallEventMultipliers = { 0.3m, 0.5m, 0.7m, 0.8m, 0.9m, 1.0m };

    //Ammonia EF temperature modifier
    /// <summary>
    /// Fixed parameters for modifying ammonia emission factor due to temperature
    /// </summary>
    public static readonly decimal[] AmmoniaEF_Temperature_FixedParameters = { 0.0m, 1.0m, 0.5m };
    /// <summary>
    /// Multiplier for ammonia emission factor when considering deviation of temperature from average
    /// </summary>
    public static readonly decimal AmmoniaEF_TemperatureDifferenceMultiplier = 0.1386m;
    /// <summary>
    /// Average UK air temperature constant
    /// </summary>
    public static readonly decimal constantUKAverageAirTemperature = 8.9m;
}