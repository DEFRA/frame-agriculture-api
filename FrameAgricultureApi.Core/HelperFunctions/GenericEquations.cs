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
    public static decimal Emission_PercentageEF(decimal source, decimal EF, decimal Uncertainty = CalculationConstants.FullPercentage)
    {
        return source * (EF * CalculationConstants.PercentageToProportion) * (Uncertainty * CalculationConstants.PercentageToProportion);
    }

    /// <summary>
    /// Calculates a decimal emission using a proportional factor and percentage uncertainty.
    /// </summary>
    public static decimal Emission_ProportionEF(decimal source, decimal EF, decimal Uncertainty = CalculationConstants.FullPercentage)
    {
        return source * EF * (Uncertainty * CalculationConstants.PercentageToProportion);
    }

    /// <summary>
    /// Generic Emission Equation
    /// </summary>
    /// <param name="source">Amount of source (N, Carbon, etc) from which to calculate emission (kg)</param>
    /// <param name="EF">Emission factor as a percentage</param>
    /// <param name="Uncertainty">Uncertainty associated with emissions as a percentage</param>
    /// <returns>kg (N2O-N, NH4, CH4, etc) emitted</returns>
    public static double Emission_PercentageEF(double source, double EF, double Uncertainty = (double)CalculationConstants.FullPercentage)
    {
        return source * (EF * (double)CalculationConstants.PercentageToProportion) * (Uncertainty * (double)CalculationConstants.PercentageToProportion);
    }
    /// <summary>
    /// Generic Emission Equation
    /// </summary>
    /// <param name="source">Amount of source (N, Carbon, etc) from which to calculate emission (kg)</param>
    /// <param name="EF">Emission factor as a proportion</param>
    /// <param name="Uncertainty">Uncertainty associated with emissions as a percentage</param>
    /// <returns>kg (N2O-N, NH4, CH4, etc) emitted</returns>
    public static double Emission_ProportionEF(double source, double EF, double Uncertainty = (double)CalculationConstants.FullPercentage)
    {
        return source * EF * (Uncertainty * (double)CalculationConstants.PercentageToProportion);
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
    /// <param name="C">the intercept or constant for the line</param>
    /// <param name="m">the gradient or slope of the line</param>
    /// <param name="X">the X value or variable value</param>
    /// <returns></returns>
    public static double SimpleLinear(double C, double m, double X)
    {
        return ((m * X) + C);
    }
    /// <summary>
    /// Equation to calculate methane emission from manure management
    /// </summary>
    /// <param name="volatileSolids">Volatile solids (kg) in excreta/manure deposited in the unit time</param>
    /// <param name="B0">Methane potential of excreta or manure (m3 per kg VS)</param>
    /// <param name="CH4_ConversionFactor">Methane conversion factor for excreta or manure</param>
    /// <param name="m3ToKg">Conversion factor to convert m3 to kg</param>
    /// <returns>Methane emission (CH4) in kg per unit time</returns>
    public static double ManureManagement_CH4(double volatileSolids, double B0, double CH4_ConversionFactor, double m3ToKg)
    {
        return volatileSolids * B0 * CH4_ConversionFactor * m3ToKg * (double)CalculationConstants.PercentageToProportion;
    }
}