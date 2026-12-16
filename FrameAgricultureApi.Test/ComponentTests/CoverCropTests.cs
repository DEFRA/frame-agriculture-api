using FrameAgricultureApi.ComponentLogic.CoverCropComponent;

namespace FrameAgricultureApi.Test.ComponentTests;

/// <summary>
/// Checks the populated scenario in FRAME-Ag_Assurance_CoverCrops_V0.xlsx,
/// sheet CoverCrop_EmissionsFromN_return. Inputs and expected outputs are taken directly from its cells.
/// </summary>
public class CoverCropTests
{
    [Fact]
    public void CoverCropEmissions_MatchesExpectedOutput()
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

        Assert.Equal(77m, emissions.N.Value);
        Assert.Equal(0.77m, emissions.Direct_N2O_N.Value);
        Assert.Equal(0.308m, emissions.Direct_NO_N.Value);
        Assert.Equal(2.31m, emissions.Direct_N2_N.Value);
        Assert.Equal(23.1m, emissions.Unmitigated_NO3_N_Leached.Value);
        Assert.Equal(12.705m, emissions.MitigatedDirect_NO3_N.Value);
        Assert.Equal(0.0952875m, emissions.IndirectLeaching_N2O_N.Value);
        Assert.Equal(0.004312m, emissions.IndirectRedeposition_N2O_N.Value);
    }
}