using FrameAgricultureApi.ComponentLogic.CoverCrops;
using FrameAgricultureApi.Core.Outputs;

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
        var adjustedFracLeach = CoverCropEquations.CalculateAdjustedFractionLeach(factors.FracLeach, coverCropRequest.CoverCropMitigationFactors.FracLeachReduction);
        var direct_N2O_N = CoverCropEquations.Direct_N2O_N(N_Return, factors.IpccEf1);
        var direct_NO3_N_Leached = CoverCropEquations.MitigatedDirect_NO3_N(N_Return, adjustedFracLeach);
        var direct_NO_N = CoverCropEquations.Direct_NO_N(direct_N2O_N, factors.NO_N_ratio);

        myEmissions.N.Value = N_Return;
        myEmissions.Direct_N2O_N.Value = direct_N2O_N;
        myEmissions.Direct_NO_N.Value = direct_NO_N;
        myEmissions.Direct_N2_N.Value = CoverCropEquations.Direct_N2_N(direct_N2O_N, factors.N2_N_ratio);
        myEmissions.Unmitigated_NO3_N_Leached.Value = coverCropRequest.CoverCropEmissionFactors.FracLeach * coverCropRequest.CoverCropInputs.N_Return;
        myEmissions.MitigatedDirect_NO3_N.Value = myEmissions.Unmitigated_NO3_N_Leached.Value * (1 - coverCropRequest.CoverCropMitigationFactors.FracLeachReduction);
        myEmissions.IndirectLeaching_N2O_N.Value = myEmissions.MitigatedDirect_NO3_N.Value * coverCropRequest.CoverCropEmissionFactors.IpccEf5;
        myEmissions.IndirectRedeposition_N2O_N.Value = CoverCropEquations.IndirectRedeposition_N2O_N(direct_NO_N, factors.IpccEf4);

        return myEmissions;
    }
}