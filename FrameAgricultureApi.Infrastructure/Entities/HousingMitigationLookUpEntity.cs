using MongoDB.Bson.Serialization.Attributes;

namespace FrameAgricultureApi.Infrastructure.Entities;

/// <summary>
/// Lookup document from the HousingMitigation collection.
/// </summary>
[BsonCollection("HousingMitigation")]
public class HousingMitigationLookUpEntity : MongoDocument
{
    [BsonElement("Ammonia_RF")]
    public int NH3_ReductionFactor { get; set; }

    [BsonElement("Component Enum")]
    public int ComponentEnum { get; set; }

    [BsonElement("Leaching_RF")]
    public int LeachingReductionFactor { get; set; }

    [BsonElement("Methane_RF")]
    public int CH4_ReductionFactor { get; set; }

    [BsonElement("Method_ID")]
    public int MethodID { get; set; }

    [BsonElement("Mineralisation_RF")]
    public int MineralisationReductionFactor { get; set; }

    [BsonElement("Name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("NitrousOxide_RF")]
    public int N2O_ReductionFactor { get; set; }

    [BsonElement("Organic Matter Type Enum")]
    public int OrganicMatterTypeEnum { get; set; }

    [BsonElement("UID")]
    public int UID { get; set; }
}