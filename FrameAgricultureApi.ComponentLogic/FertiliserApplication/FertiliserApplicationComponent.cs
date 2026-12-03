using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Outputs;
using FrameAgricultureApi.Generic;

namespace FrameAgricultureApi.ComponentLogic;

/// <summary>
/// Calculates emissions from fertiliser application.
/// </summary>
public class FertiliserApplicationComponent
{
    /// <summary>
    /// Calculates unmitigated emissions from fertiliser application.
    /// </summary>
    /// <param name="request">Application inputs and resolved emission factors.</param>
    /// <returns>Fertiliser application emissions and nitrogen-applied outputs.</returns>
    public FertiliserApplicationEmissions UnmitigatedEmissionsFertiliser(
        FertiliserApplicationUnmitigatedEmissionsFertiliserRequest request)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Calculates mitigated emissions from fertiliser application.
    /// </summary>
    /// <param name="request">Application inputs, resolved emission factors and mitigation multipliers.</param>
    /// <returns>Fertiliser application emissions and nitrogen-applied outputs.</returns>
    public FertiliserApplicationEmissions MitigatedEmissionsFertiliser(
        FertiliserApplicationMitigatedEmissionsFertiliserRequest request)
    {

        FertiliserApplicationEmissions mitigatedEmissions = new();


        //Total Annual N applied (this is the total N across all fertilisers)
        var rateN = request.Inputs.FertiliserApplications.Sum();
        var check = request.Inputs.Total_N_Applied * request.Inputs.PercentageFertiliserType * CalculationConstants.PercentageToProportion;
        var diff = Math.Abs(rateN - check);

        if (!(diff < 0.0001m))
        { throw new CustomAppException("Sum of monthly applications does not match expected total N application (i.e. has an absolute difference of more than 0.0001 kg/ha) - please check input data."); }

        //Base Emissions
        //Calculate Direct N2O-N emissions
        //unmitigated
        if (request.Inputs.FertiliserType.Equals(FertiliserType.Urea) || request.Inputs.FertiliserType.Equals(FertiliserType.UreaAmmoniumNitrate))
        {
            mitigatedEmissions.Direct_N2O_N.Value = (request.Inputs.PercentageFertiliserType * CalculationConstants.PercentageToProportion) * FertiliserFunctions.Calculate_N2O_N_UreaBasedFertiliser(
                request.Inputs.Total_N_Applied,
                CropLookup.Uncertainty_N2ON_FertiliserModelCoefficient(fertiliserType)
            )
            * multiplier.Factor_N2O;
        }
        else
        {
            mitigatedEmissions.Direct_N2O_N.Value = (request.Inputs.PercentageFertiliserType * CalculationConstants.PercentageToProportion) * FertiliserFunctions.Calculate_N2O_N_NonUreaBasedFertiliser(
                request.Inputs.Total_N_Applied,
                PhysicalLookup.RetrieveAnnualAverageRainfall(gridSquare_ID),
                CropLookup.Uncertainty_N2ON_FertiliserModelCoefficient(fertiliserType)
            )
            * multiplier.Factor_N2O;
        }

        //Calculate NH4-N emissions
        //Calculate ammonia emissions factor
        if (rateN > 0)
        {
            //calculate ammonia emissions by month
            mitigatedEmissions.Direct_NH3_N.Value = 0m;
            for (int i = 0; i < 12; i++)
            {
                Month month = (Month)i;
                double ammoniaEF = FertiliserFunctions.CalculateFertiliser_NH3_EmissionFactor(request.Inputs.FertiliserApplications[i], PhysicalLookup.RetrieveMonthlyTemperature(month, gridSquare_ID),
                    acidicSoil, PhysicalLookup.RetrieveRainfallEventProbability(gridSquare_ID), request.Inputs.FertiliserType);

                mitigatedEmissions.Direct_NH3_N.Value += FertiliserEquations.Fertiliser_NH3_Emission(request.Inputs.FertiliserApplications[i], ammoniaEF, CropLookup.Uncertainty_AmmoniaFertiliserModelCoefficient(fertiliserType));
            }
            mitigatedEmissions.Direct_NH3_N.Value *= multiplier.Factor_NH3;
        }

        //Calculate NO-N emissions
        mitigatedEmissions.Direct_NO_N.Value = GenericEquations.EmissionProportionFactor(mitigatedEmissions.Direct_N2O_N.Value, CropLookup.RetrieveRatioNON());

        //Calculate N2-N emissions
        mitigatedEmissions.Direct_N2_N.Value = GenericEquations.EmissionProportionFactor(mitigatedEmissions.Direct_N2O_N.Value, CropLookup.RetrieveRatioN2N());

        //Calculate NO3-N emissions
        mitigatedEmissions.Mitigated_NO3_N_Leached.Value = FertiliserEquations.NO3_N_Leached(rateN, CropLookup.RetrieveFracLeach());
        mitigatedEmissions.Mitigated_NO3_N_Leached.Value *= multiplier.FactorLeaching;

        //Calculate Indirect N2ON from leached NO3
        mitigatedEmissions.Indirect_N2O_N_Leached.Value = GenericEquations.EmissionPercentageFactor(mitigatedEmissions.Mitigated_NO3_N_Leached.Value, CropLookup.RetrieveIPCCEmissionFactor5());

        //Calculate Indirect N2ON from redeposition

        var source = mitigatedEmissions.Direct_NO_N.Value + mitigatedEmissions.Direct_NH3_N.Value;
        mitigatedEmissions.Indirect_N2O_N_Redeposition.Value = GenericEquations.EmissionPercentageFactor(source, CropLookup.RetrieveIPCCEmissionFactor4());

        //Calculate CH4 emissions
        //No methane emissions from fertiliser application

        //additional outputs - e.g NApplied etc
        mitigatedEmissions.N_Applied.Value = rateN;

        return mitigatedEmissions;
    }
}