namespace FrameAgricultureApi.Core.Enums;

/// <summary>
/// Component identifiers used by the mitigation lookup data.
/// </summary>
public enum ComponentType
{
    /// <summary>Fertiliser application.</summary>
    FertiliserApplication = 1,
    /// <summary>Crop residues.</summary>
    CropResidues = 2,
    /// <summary>Manure management in yards.</summary>
    ManureManagementYards = 3,
    /// <summary>Manure management in housing.</summary>
    ManureManagementHousing = 4,
    /// <summary>Manure management in storage.</summary>
    ManureManagementStorage = 5,
    /// <summary>Manure spreading.</summary>
    ManureSpreading = 6
}