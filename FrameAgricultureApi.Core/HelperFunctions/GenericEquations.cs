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
    public static decimal EmissionPercentageFactor(decimal source, decimal emissionFactor)
    {
        return source * emissionFactor;
    }

    /// <summary>
    /// Calculates a decimal emission using a proportional factor and percentage uncertainty.
    /// </summary>
    public static decimal EmissionProportionFactor(decimal source, decimal emissionFactor)
    {
        return source * emissionFactor;
    }

    /// <summary>
    /// Generic ratio equation
    /// </summary>
    /// <param name="source">kg source</param>
    /// <param name="ratio">ratio of source to output</param>
    /// <returns>kg output</returns>
    public static decimal SourceOutputRatio(decimal source, decimal ratio) { return source * ratio; }
    /// <summary>
    /// Equation to calculate Y for simple regression line Y = mX + C
    /// </summary>
    /// <param name="c">the intercept or constant for the line</param>
    /// <param name="m">the gradient or slope of the line</param>
    /// <param name="x">the X value or variable value</param>
    /// <returns></returns>
    public static decimal SimpleLinear(decimal c, decimal m, decimal x)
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
    public static decimal ManureManagement_CH4(decimal volatileSolids, decimal b0, decimal conversionFactor_CH4, decimal m3ToKg)
    {
        return volatileSolids * b0 * conversionFactor_CH4 * m3ToKg * CalculationConstants.PercentageToProportion;
    }
}