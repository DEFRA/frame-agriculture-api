using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Generic;

namespace FrameAgricultureApi.ComponentLogic.CoverCrops;

public static class CoverCropEquations
{
    /// <summary>Calculates direct N2O-N from returned N and a proportional emission factor.</summary>
    public static decimal Direct_N2O_N(decimal returned_N, decimal emissionFactor)
    {
        return GenericEquations.EmissionProportionFactor(returned_N, emissionFactor);
    }

    /// <summary>Calculates mitigated direct NO3-N from returned N and the adjusted leaching proportion.</summary>
    public static decimal MitigatedDirect_NO3_N(decimal returned_N, decimal adjustedLeachingFraction)
    {
        return GenericEquations.EmissionProportionFactor(returned_N, adjustedLeachingFraction);
    }

    /// <summary>Calculates indirect N2O-N from leached NO3-N and a proportional emission factor.</summary>
    public static decimal IndirectLeaching_N2O_N(decimal leached_NO3_N, decimal emissionFactor)
    {
        return GenericEquations.EmissionProportionFactor(leached_NO3_N, emissionFactor);
    }

    /// <summary>Calculates direct NO-N using its ratio to direct N2O-N.</summary>
    public static decimal Direct_NO_N(decimal direct_N2O_N, decimal ratio_NO_N)
    {
        return GenericEquations.EmissionProportionFactor(direct_N2O_N, ratio_NO_N);
    }

    /// <summary>Calculates direct N2-N using its ratio to direct N2O-N.</summary>
    public static decimal Direct_N2_N(decimal direct_N2O_N, decimal ratio_N2_N)
    {
        return GenericEquations.EmissionProportionFactor(direct_N2O_N, ratio_N2_N);
    }

    /// <summary>Calculates indirect N2O-N from redeposited NO-N and a proportional emission factor.</summary>
    public static decimal IndirectRedeposition_N2O_N(decimal direct_NO_N, decimal emissionFactor)
    {
        return GenericEquations.EmissionProportionFactor(direct_NO_N, emissionFactor);
    }

    public static decimal CalculateAdjustedFractionLeach(decimal fractionLeach, decimal fractionLeachReduction)
    {
        return fractionLeach * ((CalculationConstants.FullPercentage - fractionLeachReduction) * CalculationConstants.PercentageToProportion);
    }
}