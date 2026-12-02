using FrameAgricultureApi.Core.Constants;

namespace FrameAgricultureApi.ComponentLogic.CoverCrops;

public static class CoverCropFunction
{
    public static decimal CalculateAdjustedFractionLeach(decimal fractionLeach, decimal fractionLeachReduction)
    {
        return fractionLeach * ((CalculationConstants.FullPercentage - fractionLeachReduction) * CalculationConstants.PercentageToProportion);
    }
}