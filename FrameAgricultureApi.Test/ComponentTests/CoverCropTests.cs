using FrameAgricultureApi.ComponentLogic.CoverCropComponent;
using FrameAgricultureApi.Core.Outputs;

namespace FrameAgricultureApi.Test.ComponentTests;

/// <summary>
/// Checks the populated scenario in FRAME-Ag_Assurance_CoverCrops_V0.xlsx,
/// sheet CoverCrop_EmissionsFromN_return. Inputs and expected outputs are taken directly from its cells.
/// </summary>
public class CoverCropTests
{
    // Cell, output property and expected value. Decimal values omit Excel's binary rounding artefacts.
    public static TheoryData<string, string, decimal> WorkbookOutputs => new()
    {
        { "D20", nameof(CoverCropEmissions.N), 77m },
        { "D22", nameof(CoverCropEmissions.Direct_N2O_N), 0.77m },
        { "D24", nameof(CoverCropEmissions.Direct_NO_N), 0.308m },
        { "D26", nameof(CoverCropEmissions.Direct_N2_N), 2.31m },
        { "D29", nameof(CoverCropEmissions.Unmitigated_NO3_N_Leached), 23.1m },
        { "D30", nameof(CoverCropEmissions.MitigatedDirect_NO3_N), 12.705m },
        { "D32", nameof(CoverCropEmissions.IndirectLeaching_N2O_N), 0.0952875m },
        { "D34", nameof(CoverCropEmissions.IndirectRedeposition_N2O_N), 0.004312m },
    };

    [Theory]
    [MemberData(nameof(WorkbookOutputs))]
    public void CoverCropEmissions_MatchesWorkbookOutput(string cell, string outputProperty, decimal expected)
    {
        var request = new CoverCropRequest
        {
            CoverCropInputs = new CoverCropInputs
            {
                N_Return = 77m // D3: kg N/ha.
            },
            CoverCropEmissionFactors = new CoverCropEmissionFactors
            {
                IpccEf1 = 0.01m, // D6.
                IpccEf4 = 0.014m, // D7.
                IpccEf5 = 0.0075m, // D8.
                FracLeach = 0.3m, // D9: proportion.
                NO_N_ratio = 0.4m, // D10.
                N2_N_ratio = 3m // D11.
            },
            CoverCropMitigationFactors = new CoverCropMitigationFactors
            {
                FracLeachReduction = 0.45m // D14: proportion.
            }
        };

        var emissions = new CoverCropsComponent().CoverCropEmissions(request);
        var actual = outputProperty switch
        {
            nameof(CoverCropEmissions.N) => emissions.N.Value,
            nameof(CoverCropEmissions.Direct_N2O_N) => emissions.Direct_N2O_N.Value,
            nameof(CoverCropEmissions.Direct_NO_N) => emissions.Direct_NO_N.Value,
            nameof(CoverCropEmissions.Direct_N2_N) => emissions.Direct_N2_N.Value,
            nameof(CoverCropEmissions.Unmitigated_NO3_N_Leached) => emissions.Unmitigated_NO3_N_Leached.Value,
            nameof(CoverCropEmissions.MitigatedDirect_NO3_N) => emissions.MitigatedDirect_NO3_N.Value,
            nameof(CoverCropEmissions.IndirectLeaching_N2O_N) => emissions.IndirectLeaching_N2O_N.Value,
            nameof(CoverCropEmissions.IndirectRedeposition_N2O_N) => emissions.IndirectRedeposition_N2O_N.Value,
            _ => throw new ArgumentOutOfRangeException(nameof(outputProperty), outputProperty, "Unknown workbook output.")
        };

        Assert.True(expected == actual,
            $"CoverCrop_EmissionsFromN_return!{cell} ({outputProperty}): expected {expected}, actual {actual}.");
    }
}