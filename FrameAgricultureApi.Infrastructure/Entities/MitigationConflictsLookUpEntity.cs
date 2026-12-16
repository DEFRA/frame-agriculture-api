using FrameAgricultureApi.Core.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FrameAgricultureApi.Infrastructure.Entities;

/// <summary>
/// A pair of mutually conflicting mitigation methods from the MitigationConflicts collection.
/// </summary>
[BsonCollection("MitigationConflicts")]
public class MitigationConflictsLookUpEntity : MongoDocument
{
    [BsonElement("optionA")]
    [BsonRepresentation(BsonType.Int32)]
    public MitigationMethod OptionA { get; set; }

    [BsonElement("optionB")]
    [BsonRepresentation(BsonType.Int32)]
    public MitigationMethod OptionB { get; set; }
}