using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Entities;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure.Lookups;

public class MongoMitigationConflictLookup : IMitigationConflictLookup
{
    private readonly IMongoService<MitigationConflictsLookUpEntity> _collection;

    public MongoMitigationConflictLookup(IMongoService<MitigationConflictsLookUpEntity> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public IReadOnlyList<(MitigationMethod OptionA, MitigationMethod OptionB)> GetConflicts()
    {
        return _collection.Find(Builders<MitigationConflictsLookUpEntity>.Filter.Empty)
            .Select(conflict => (conflict.OptionA, conflict.OptionB))
            .ToList();
    }
}