using FrameAgricultureApi.ComponentLogic.CoverCrops;
using FrameAgricultureApi.Core.Outputs;
using FrameAgricultureApi.Generic;

namespace FrameAgricultureApi.ComponentLogic.CoverCropComponent;

/// <summary>
/// Calculates emissions from cover crops.
/// </summary>
public class CoverCropsComponent
{
    public CoverCropEmissions CoverCropEmissions(CoverCropRequest coverCropRequest)
    {
        CoverCropEmissions myEmissions = new();

        var N_Return = coverCropRequest.CoverCropInputs.N_Return;
        var factors = coverCropRequest.CoverCropEmissionFactors;
        var adjustedFracLeach = CoverCropFunction.CalculateAdjustedFractionLeach(factors.FracLeach, coverCropRequest.CoverCropMitigationFactors.FracLeachReduction);
        var direct_N2O_N = GenericEquations.EmissionPercentageFactor(N_Return, factors.IpccEf1);
        var direct_NO3_N_Leached = GenericEquations.EmissionPercentageFactor(N_Return, adjustedFracLeach);
        var direct_NO_N = GenericEquations.EmissionProportionFactor(direct_N2O_N, factors.NO_N_ratio);

        myEmissions.N.Value = N_Return;
        myEmissions.Direct_N2O_N.Value = direct_N2O_N;
        myEmissions.Mitigated_NO3_N_Leached.Value = direct_NO3_N_Leached;
        myEmissions.Indirect_N2O_N_Leached.Value = GenericEquations.EmissionPercentageFactor(direct_NO3_N_Leached, factors.IpccEf5);
        myEmissions.Direct_NO_N.Value = direct_NO_N;
        myEmissions.Direct_N2_N.Value = GenericEquations.EmissionProportionFactor(direct_N2O_N, factors.N2_N_ratio);
        myEmissions.Indirect_N2O_N_Redeposition.Value = GenericEquations.EmissionPercentageFactor(direct_NO_N, factors.IpccEf4);

        return myEmissions;
    }
}