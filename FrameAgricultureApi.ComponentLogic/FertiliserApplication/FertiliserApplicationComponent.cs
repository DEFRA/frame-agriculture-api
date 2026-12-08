using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Core.Outputs;
using FrameAgricultureApi.Generic;

namespace FrameAgricultureApi.ComponentLogic;

/// <summary>
/// Calculates emissions from fertiliser application.
/// </summary>
public class FertiliserApplicationComponent
{
    private readonly IFertiliserMitigationLookup _mitigationLookup;

    public FertiliserApplicationComponent(IFertiliserMitigationLookup mitigationLookup)
    {
        _mitigationLookup = mitigationLookup ?? throw new ArgumentNullException(nameof(mitigationLookup));
    }

    /// <summary>
    /// Calculates mitigated emissions from fertiliser application.
    /// </summary>
    /// <param name="request">Application inputs and resolved emission factors.</param>
    /// <param name="methods">Selected mitigation methods.</param>
    /// <returns>Fertiliser application emissions and nitrogen-applied outputs.</returns>
    public FertiliserApplicationEmissions FertiliserApplicationEmissions(
        FertiliserApplicationMitigatedEmissionsFertiliserRequest request)
    {

        FertiliserApplicationEmissions mitigatedEmissions = new();


        //Total Annual N applied (this is the total N across all fertilisers)
        var rateN = request.Inputs.FertiliserApplications.Values.Sum();
        var check = request.Inputs.Total_N_Applied * CalculationConstants.PercentageToProportion;

        //Base Emissions
        //Calculate Direct N2O-N emissions
        //unmitigated
        if (request.Inputs.FertiliserType.Equals(FertiliserType.Urea) || request.Inputs.FertiliserType.Equals(FertiliserType.UreaAmmoniumNitrate))
        {
            mitigatedEmissions.Direct_N2O_N.Value = FertiliserFunctions.Calculate_N2O_N_UreaBasedFertiliser(
                request.Inputs.Total_N_Applied
            )
            * (1.00m - request.MitigationFactors.N2O_ReductionFactor);
        }
        else
        {
            mitigatedEmissions.Direct_N2O_N.Value = FertiliserFunctions.Calculate_N2O_N_NonUreaBasedFertiliser(
                request.Inputs.Total_N_Applied,
                request.EmissionFactors.N2O_N_EmissionFactor
            )
            * (1.00m - request.MitigationFactors.N2O_ReductionFactor);
        }

        foreach (var month in CalculationConstants.MonthsOfYear)
        {
            mitigatedEmissions.Direct_NH3_N.Value += FertiliserEquations.Fertiliser_NH3_Emission(request.Inputs.FertiliserApplications[month],
            request.EmissionFactors.NH3_N_MonthlyEmissionFactor[month]);
        }

        mitigatedEmissions.MitigatedDirect_NH3_N.Value = mitigatedEmissions.Direct_NH3_N.Value * (1.0m - request.MitigationFactors.NH3_ReductionFactor);

        //Calculate NO-N emissions
        mitigatedEmissions.Direct_NO_N.Value = GenericEquations.EmissionProportionFactor(mitigatedEmissions.Direct_N2O_N.Value, request.EmissionFactors.NO_N_Ratio);

        //Calculate N2-N emissions
        mitigatedEmissions.Direct_N2_N.Value = GenericEquations.EmissionProportionFactor(mitigatedEmissions.Direct_N2O_N.Value, request.EmissionFactors.N2_N_Ratio);

        //Calculate NO3-N emissions
        mitigatedEmissions.Mitigated_NO3_N_Leached.Value = FertiliserEquations.NO3_N_Leached(rateN, request.EmissionFactors.FracLeach);
        mitigatedEmissions.Mitigated_NO3_N_Leached.Value *= 1.0m - request.MitigationFactors.LeachingReductionFactor;

        //Calculate Indirect N2ON from leached NO3
        mitigatedEmissions.Indirect_N2O_N_Leached.Value = GenericEquations.EmissionPercentageFactor(mitigatedEmissions.Mitigated_NO3_N_Leached.Value, request.EmissionFactors.IpccEf5);

        //Calculate Indirect N2ON from redeposition
        var source = mitigatedEmissions.Direct_NO_N.Value + mitigatedEmissions.MitigatedDirect_NH3_N.Value;
        mitigatedEmissions.Indirect_N2O_N_Redeposition.Value = GenericEquations.EmissionPercentageFactor(source, request.EmissionFactors.IpccEf4);

        //Calculate CH4 emissions
        //No methane emissions from fertiliser application

        //additional outputs - e.g NApplied etc
        mitigatedEmissions.N_Applied.Value = rateN;

        return mitigatedEmissions;
    }
}