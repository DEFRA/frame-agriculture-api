using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Core.Outputs;

namespace FrameAgricultureApi.ComponentLogic.FertiliserApplication;

/// <summary>Resolves the physical inputs and emission factors described by the fertiliser workbook's _Helper sheets.</summary>
public class FertiliserApplicationInputLookup
{
    private readonly IPhysicalLookup _physicalLookup;
    private readonly IFertiliserLookup _fertiliserLookup;

    public FertiliserApplicationInputLookup(IPhysicalLookup physicalLookup, IFertiliserLookup fertiliserLookup)
    {
        _physicalLookup = physicalLookup ?? throw new ArgumentNullException(nameof(physicalLookup));
        _fertiliserLookup = fertiliserLookup ?? throw new ArgumentNullException(nameof(fertiliserLookup));
    }

    /// <summary>Resolves annual rainfall, monthly climate values and rainfall-event probabilities for one grid cell.</summary>
    public FertiliserApplicationPhysicalInputLookupOutput GetPhysicalInputs(int gridCell)
    {
        var physical = _physicalLookup.GetByCell(gridCell);

        return new FertiliserApplicationPhysicalInputLookupOutput
        {
            GridCell = physical.Cell,
            AnnualAverageRainfall = physical.AnnualRainfall,
            MonthlyTemperatures = new Dictionary<Month, decimal>
            {
                [Month.January] = physical.JanuaryTemperature,
                [Month.February] = physical.FebruaryTemperature,
                [Month.March] = physical.MarchTemperature,
                [Month.April] = physical.AprilTemperature,
                [Month.May] = physical.MayTemperature,
                [Month.June] = physical.JuneTemperature,
                [Month.July] = physical.JulyTemperature,
                [Month.August] = physical.AugustTemperature,
                [Month.September] = physical.SeptemberTemperature,
                [Month.October] = physical.OctoberTemperature,
                [Month.November] = physical.NovemberTemperature,
                [Month.December] = physical.DecemberTemperature
            },
            MonthlyRainfall = new Dictionary<Month, decimal>
            {
                [Month.January] = physical.JanuaryRainfall,
                [Month.February] = physical.FebruaryRainfall,
                [Month.March] = physical.MarchRainfall,
                [Month.April] = physical.AprilRainfall,
                [Month.May] = physical.MayRainfall,
                [Month.June] = physical.JuneRainfall,
                [Month.July] = physical.JulyRainfall,
                [Month.August] = physical.AugustRainfall,
                [Month.September] = physical.SeptemberRainfall,
                [Month.October] = physical.OctoberRainfall,
                [Month.November] = physical.NovemberRainfall,
                [Month.December] = physical.DecemberRainfall
            },
            RainfallEventProbabilities =
            [
                physical.EventLag1, physical.EventLag2, physical.EventLag3,
                physical.EventLag4, physical.EventLag5, physical.EventLag6
            ]
        };
    }

    /// <summary>
    /// Calculates N2O-N and monthly NH3-N factors and resolves the remaining reference factors.
    /// All emission factors and leaching fractions are proportions; ratios retain their original scale.
    /// The total N rate includes all fertilisers; monthly rates describe only the selected fertiliser.
    /// </summary>
    public FertiliserApplicationMitigatedEmissionsFertiliserRequestEmissionFactors GetEmissionFactors(
        FertiliserApplicationPhysicalInputLookupOutput physicalInputs, FertiliserType fertiliserType,
        decimal total_N_Applied, IReadOnlyDictionary<Month, decimal> fertiliserApplications, bool alkalineSoil)
    {
        ArgumentNullException.ThrowIfNull(physicalInputs);
        ArgumentNullException.ThrowIfNull(fertiliserApplications);
        ArgumentOutOfRangeException.ThrowIfNegative(total_N_Applied);
        if (!Enum.IsDefined(fertiliserType) || fertiliserType == FertiliserType.Unfertilised)
        {
            throw new ArgumentOutOfRangeException(nameof(fertiliserType), fertiliserType, "Unsupported fertiliser type.");
        }

        ValidateMonths(fertiliserApplications, nameof(fertiliserApplications));
        ValidateMonths(physicalInputs.MonthlyTemperatures, nameof(physicalInputs.MonthlyTemperatures));
        ArgumentNullException.ThrowIfNull(physicalInputs.RainfallEventProbabilities);
        if (physicalInputs.RainfallEventProbabilities.Length != 6 ||
            physicalInputs.RainfallEventProbabilities.Any(probability => probability < 0m || probability > 1m))
        {
            throw new ArgumentException("Provide six rainfall-event probabilities between zero and one.", nameof(physicalInputs));
        }

        var monthlyFactors = new Dictionary<Month, decimal>();
        foreach (var month in CalculationConstants.MonthsOfYear)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(fertiliserApplications[month], nameof(fertiliserApplications));
            monthlyFactors[month] = FertiliserEquations.CalculateProportional_NH3_EmissionFactor(
                fertiliserApplications[month], physicalInputs.MonthlyTemperatures[month], alkalineSoil,
                physicalInputs.RainfallEventProbabilities, fertiliserType);
        }

        return new FertiliserApplicationMitigatedEmissionsFertiliserRequestEmissionFactors
        {
            N2O_N_EmissionFactor = FertiliserEquations.Calculate_N2O_N_EmissionFactor(
                total_N_Applied, physicalInputs.AnnualAverageRainfall, fertiliserType),
            NH3_N_MonthlyEmissionFactor = monthlyFactors,
            IpccEf1 = _fertiliserLookup.GetEmissionFactor("IPCCEF1"),
            IpccEf4 = _fertiliserLookup.GetEmissionFactor("IPCCEF4"),
            IpccEf5 = _fertiliserLookup.GetEmissionFactor("IPCCEF5"),
            FracLeach = _fertiliserLookup.GetEmissionFactor("FracLeach"),
            NO_N_Ratio = _fertiliserLookup.GetEmissionFactor("Ratio_NON"),
            N2_N_Ratio = _fertiliserLookup.GetEmissionFactor("Ratio_N2N")
        };
    }

    private static void ValidateMonths(IReadOnlyDictionary<Month, decimal> values, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(values, parameterName);
        if (values.Count != CalculationConstants.MonthsPerYear ||
            CalculationConstants.MonthsOfYear.Any(month => !values.ContainsKey(month)))
        {
            throw new ArgumentException("Provide exactly one value for each month from January to December.", parameterName);
        }
    }
}