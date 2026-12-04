using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Entities;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure.Lookups;

public class MongoFertiliserLookup : IFertiliserLookup
{
    private readonly IMongoService<FertiliserRatioEfsLookUpEntity> _collection;

    public MongoFertiliserLookup(IMongoService<FertiliserRatioEfsLookUpEntity> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public decimal GetEmissionFactor(string parameter)
    {
        var filter = Builders<FertiliserRatioEfsLookUpEntity>.Filter.Eq(factor => factor.Parameter, parameter);
        var lookup = _collection.FindOne(filter)
            ?? throw new InvalidOperationException($"Fertiliser emission factor '{parameter}' was not found.");

        return (decimal)lookup.Value;
    }
}