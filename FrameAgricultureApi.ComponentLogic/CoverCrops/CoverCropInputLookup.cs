using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Outputs;
using FrameAgricultureApi.Core.Lookups;

namespace FrameAgricultureApi.ComponentLogic.CoverCropComponent;

/// <summary>
/// Resolves cover crop calculation inputs from reference data.
/// </summary>
public class CoverCropInputLookup
{
    private readonly ICoverCropLookup _coverCropLookup;
    private readonly IFertiliserLookup _fertiliserLookup;

    public CoverCropInputLookup(
        ICoverCropLookup coverCropLookup,
        IFertiliserLookup fertiliserLookup)
    {
        _coverCropLookup = coverCropLookup ?? throw new ArgumentNullException(nameof(coverCropLookup));
        _fertiliserLookup = fertiliserLookup ?? throw new ArgumentNullException(nameof(fertiliserLookup));
    }

    public CoverCropInputLookupOutput CoverCropEmissionInputHelper(CoverCropType coverCropType)
    {
        var output = new CoverCropInputLookupOutput();
        output.CoverCropInputsHelper.N_Return.Value = _coverCropLookup.GetValue(coverCropType, "N return");

        var factors = output.CoverCropEmissionFactorsHelper;
        factors.IpccEf1.Value = _fertiliserLookup.GetEmissionFactor("IPCCEF1");
        factors.IpccEf4.Value = _fertiliserLookup.GetEmissionFactor("IPCCEF4");
        factors.IpccEf5.Value = _fertiliserLookup.GetEmissionFactor("IPCCEF5");
        factors.FracLeach.Value = _fertiliserLookup.GetEmissionFactor("FracLeach");
        factors.NO_N_ratio.Value = _fertiliserLookup.GetEmissionFactor("Ratio_NON");
        factors.N2_N_ratio.Value = _fertiliserLookup.GetEmissionFactor("Ratio_N2N");

        output.CoverCropMitigationFactorsHelper.FracLeachReduction.Value = _coverCropLookup.GetValue(coverCropType, "Frac Leach reduction");
        return output;
    }
}