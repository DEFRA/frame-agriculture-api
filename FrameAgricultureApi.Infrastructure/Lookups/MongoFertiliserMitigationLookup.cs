using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Entities;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure.Lookups;

public class MongoFertiliserMitigationLookup : IFertiliserMitigationLookup
{
    private readonly IMongoService<FertiliserMitigationLookUpEntity> _collection;

    public MongoFertiliserMitigationLookup(IMongoService<FertiliserMitigationLookUpEntity> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public FertiliserMitigationReductionFactors GetReductionFactors(ComponentType component, FertiliserType fertiliserType,
        MitigationMethod mitigationMethod)
    {
        var filter = Builders<FertiliserMitigationLookUpEntity>.Filter.Eq(mitigation => mitigation.Component, (int)component)
            & Builders<FertiliserMitigationLookUpEntity>.Filter.Eq(mitigation => mitigation.FertiliserSource, (int)fertiliserType)
            & Builders<FertiliserMitigationLookUpEntity>.Filter.Eq(mitigation => mitigation.MethodID, (int)mitigationMethod);
        var lookup = _collection.FindOne(filter)
            ?? throw new InvalidOperationException(
                $"Fertiliser mitigation '{mitigationMethod}' was not found for component '{component}' and fertiliser type '{fertiliserType}'.");

        return new FertiliserMitigationReductionFactors(
            lookup.NH3_ReductionFactor, lookup.LeachingReductionFactor, lookup.CH4_ReductionFactor, lookup.MineralisationReductionFactor, lookup.N2O_ReductionFactor);
    }
}