using FrameAgricultureApi.Core.Constants;

namespace FrameAgricultureApi.Generic;

/// <summary>
/// Generic Equation class containing the generic equations used within the UK GHG AEIA calculations.
/// </summary>
public static class GenericEquations
{
    /// <summary>
    /// Calculates a decimal emission using a percentage factor and percentage uncertainty.
    /// </summary>
    public static decimal EmissionPercentageFactor(decimal source, decimal emissionFactor, decimal uncertainty = CalculationConstants.FullPercentage)
    {
        return source * (emissionFactor * CalculationConstants.PercentageToProportion) * (uncertainty * CalculationConstants.PercentageToProportion);
    }

    /// <summary>
    /// Calculates a decimal emission using a proportional factor and percentage uncertainty.
    /// </summary>
    public static decimal EmissionProportionFactor(decimal source, decimal emissionFactor, decimal uncertainty = CalculationConstants.FullPercentage)
    {
        return source * emissionFactor * (uncertainty * CalculationConstants.PercentageToProportion);
    }

    /// <summary>
    /// Generic Emission Equation
    /// </summary>
    /// <param name="source">Amount of source (N, Carbon, etc) from which to calculate emission (kg)</param>
    /// <param name="emissionFactor">Emission factor as a percentage</param>
    /// <param name="uncertainty">Uncertainty associated with emissions as a percentage</param>
    /// <returns>kg (N2O-N, NH4, CH4, etc) emitted</returns>
    public static double EmissionPercentageFactor(double source, double emissionFactor, double uncertainty = (double)CalculationConstants.FullPercentage)
    {
        return source * (emissionFactor * (double)CalculationConstants.PercentageToProportion) * (uncertainty * (double)CalculationConstants.PercentageToProportion);
    }
    /// <summary>
    /// Generic Emission Equation
    /// </summary>
    /// <param name="source">Amount of source (N, Carbon, etc) from which to calculate emission (kg)</param>
    /// <param name="emissionFactor">Emission factor as a proportion</param>
    /// <param name="uncertainty">Uncertainty associated with emissions as a percentage</param>
    /// <returns>kg (N2O-N, NH4, CH4, etc) emitted</returns>
    public static double EmissionProportionFactor(double source, double emissionFactor, double uncertainty = (double)CalculationConstants.FullPercentage)
    {
        return source * emissionFactor * (uncertainty * (double)CalculationConstants.PercentageToProportion);
    }

    /// <summary>
    /// Generic ratio equation
    /// </summary>
    /// <param name="source">kg source</param>
    /// <param name="ratio">ratio of source to output</param>
    /// <returns>kg output</returns>
    public static double SourceOutputRatio(double source, double ratio) { return source * ratio; }
    /// <summary>
    /// Equation to calculate Y for simple regression line Y = mX + C
    /// </summary>
    /// <param name="c">the intercept or constant for the line</param>
    /// <param name="m">the gradient or slope of the line</param>
    /// <param name="x">the X value or variable value</param>
    /// <returns></returns>
    public static double SimpleLinear(double c, double m, double x)
    {
        return ((m * x) + c);
    }
    /// <summary>
    /// Equation to calculate methane emission from manure management
    /// </summary>
    /// <param name="volatileSolids">Volatile solids (kg) in excreta/manure deposited in the unit time</param>
    /// <param name="b0">Methane potential of excreta or manure (m3 per kg VS)</param>
    /// <param name="conversionFactor_CH4">Methane conversion factor for excreta or manure</param>
    /// <param name="m3ToKg">Conversion factor to convert m3 to kg</param>
    /// <returns>Methane emission (CH4) in kg per unit time</returns>
    public static double ManureManagement_CH4(double volatileSolids, double b0, double conversionFactor_CH4, double m3ToKg)
    {
        return volatileSolids * b0 * conversionFactor_CH4 * m3ToKg * (double)CalculationConstants.PercentageToProportion;
    }
}