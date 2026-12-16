using FrameAgricultureApi.Core.Inputs;

namespace FrameAgricultureApi.Test.UnitTests;

/// <summary>
/// Fixtures from FLEA.Libraries.Fertiliser/FertiliserEquationParameters.cs.
/// These supply the coefficients the original tests used implicitly.
/// </summary>
internal static class FertiliserTestParameters
{
    public static FertiliserUrea_N2O_N_Parameters CreateUrea_N2O_N()
    {
        return new FertiliserUrea_N2O_N_Parameters
        {
            Intercept = 0.8404m,
            RateMultiplier = 0.001518m,
            Subtractor = 1.63m,
            LogNormalTransformScalar = 1.01107m
        };
    }

    public static FertiliserOther_N2O_N_Parameters CreateOther_N2O_N()
    {
        return new FertiliserOther_N2O_N_Parameters
        {
            Intercept = 0.570m,
            RainfallMultiplier = 0.3962m,
            MaximumRainfall = 1300m,
            RainfallDivisor = 1000m,
            RateMultiplier = 0.00019420m,
            RainfallRateMultiplier = 0.0032480m,
            Subtractor = 1.63m,
            LogNormalTransformScalar = 1.0197m
        };
    }

    public static Fertiliser_NH3_Parameters Create_NH3()
    {
        return new Fertiliser_NH3_Parameters
        {
            UreaBaseEmissionFactor = 45m,
            UreaAmmoniumNitrateBaseEmissionFactor = 23m,
            OtherBaseEmissionFactor = 1.8m,
            MinimumRate = 30m,
            MaximumRate = 150m,
            LowRateMultiplier = 0.62m,
            RateMultiplier = 0.0032m,
            RateIntercept = 0.5238m,
            RainfallEventMultipliers = [0.3m, 0.5m, 0.7m, 0.8m, 0.9m, 1m],
            MinimumTemperatureMultiplier = 0m,
            MaximumTemperatureMultiplier = 1m,
            TemperatureScalar = 0.5m,
            TemperatureDifferenceMultiplier = 0.1386m,
            AverageAirTemperature = 8.9m,
            AcidicSoilEmissionFactor = 1.8m,
            EmissionFactorScalar = 0.94m
        };
    }
}