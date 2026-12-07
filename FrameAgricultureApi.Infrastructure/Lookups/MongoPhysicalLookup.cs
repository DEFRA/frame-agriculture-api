using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Entities;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure.Lookups;

public class MongoPhysicalLookup : IPhysicalLookup
{
    private readonly IMongoService<PhysicalLookUpEntity> _collection;

    public MongoPhysicalLookup(IMongoService<PhysicalLookUpEntity> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public PhysicalData GetByCell(int cell)
    {
        var filter = Builders<PhysicalLookUpEntity>.Filter.Eq(physical => physical.Cell, cell);
        var document = _collection.FindOne(filter)
            ?? throw new InvalidOperationException($"Physical lookup for cell '{cell}' was not found.");

        return new PhysicalData
        {
            Cell = document.Cell,
            CentroidEasting = document.CentroidEasting,
            CentroidNorthing = document.CentroidNorthing,
            SummerRainfall = document.SummerRainfall,
            AnnualRainfall = document.AnnualRainfall,
            AnnualTemperature = document.AnnualTemperature,
            JanuaryTemperature = document.JanuaryTemperature,
            FebruaryTemperature = document.FebruaryTemperature,
            MarchTemperature = document.MarchTemperature,
            AprilTemperature = document.AprilTemperature,
            MayTemperature = document.MayTemperature,
            JuneTemperature = document.JuneTemperature,
            JulyTemperature = document.JulyTemperature,
            AugustTemperature = document.AugustTemperature,
            SeptemberTemperature = document.SeptemberTemperature,
            OctoberTemperature = document.OctoberTemperature,
            NovemberTemperature = document.NovemberTemperature,
            DecemberTemperature = document.DecemberTemperature,
            JanuaryRainfall = document.JanuaryRainfall,
            FebruaryRainfall = document.FebruaryRainfall,
            MarchRainfall = document.MarchRainfall,
            AprilRainfall = document.AprilRainfall,
            MayRainfall = document.MayRainfall,
            JuneRainfall = document.JuneRainfall,
            JulyRainfall = document.JulyRainfall,
            AugustRainfall = document.AugustRainfall,
            SeptemberRainfall = document.SeptemberRainfall,
            OctoberRainfall = document.OctoberRainfall,
            NovemberRainfall = document.NovemberRainfall,
            DecemberRainfall = document.DecemberRainfall,
            EventLag1 = document.EventLag1,
            EventLag2 = document.EventLag2,
            EventLag3 = document.EventLag3,
            EventLag4 = document.EventLag4,
            EventLag5 = document.EventLag5,
            EventLag6 = document.EventLag6
        };
    }
}