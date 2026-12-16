using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Entities;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure.Lookups;

public class MongoCoverCropLookup : ICoverCropLookup
{
    private readonly IMongoService<CoverCropLookUpEntity> _collection;

    public MongoCoverCropLookup(IMongoService<CoverCropLookUpEntity> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public decimal GetValue(CoverCropType coverCropType, string item)
    {
        var filter = Builders<CoverCropLookUpEntity>.Filter.Eq(crop => crop.CoverCropType, coverCropType)
            & Builders<CoverCropLookUpEntity>.Filter.Eq(crop => crop.Item, item);
        var lookup = _collection.FindOne(filter)
            ?? throw new InvalidOperationException($"Cover crop lookup '{item}' was not found for cover crop type '{coverCropType}'.");

        return (decimal)lookup.Value;
    }
}