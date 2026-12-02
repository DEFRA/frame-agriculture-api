using System;

namespace FrameAgricultureApi.ComponentLogic.CoverCrops;

public static class CoverCropFunction
{
    public static decimal CalculateAdjustedFractionLeach(decimal fractionLeach, decimal fractionLeachReduction)
    {
        return fractionLeach * ((100m - fractionLeachReduction) * 0.01m);
    }
}
