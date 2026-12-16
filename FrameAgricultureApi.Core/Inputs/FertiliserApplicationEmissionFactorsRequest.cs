using System.ComponentModel.DataAnnotations;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Outputs;

namespace FrameAgricultureApi.Core.Inputs;

/// <summary>Inputs needed to resolve fertiliser emission factors using the workbook helpers.</summary>
public class FertiliserApplicationEmissionFactorsRequest
{
    /// <summary>Physical inputs returned by the physical-inputs endpoint.</summary>
    [Required]
    public required FertiliserApplicationPhysicalInputLookupOutput PhysicalInputs { get; set; }

    [Required]
    [EnumDataType(typeof(FertiliserType))]
    public required FertiliserType FertiliserType { get; set; }

    /// <summary>Total N applied across all fertilisers, in kilograms per hectare.</summary>
    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public required decimal Total_N_Applied { get; set; }

    /// <summary>Monthly N applications of the selected fertiliser, in kilograms per hectare.</summary>
    [Required]
    [MinLength(12)]
    [MaxLength(12)]
    public required Dictionary<Month, decimal> FertiliserApplications { get; set; }

    /// <summary>Whether the soil is alkaline, as defined by the workbook helpers.</summary>
    [Required]
    public required bool AlkalineSoil { get; set; }
}