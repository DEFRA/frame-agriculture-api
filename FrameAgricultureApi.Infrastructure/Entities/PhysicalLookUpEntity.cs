using MongoDB.Bson.Serialization.Attributes;

namespace FrameAgricultureApi.Infrastructure.Entities;

/// <summary>Lookup document from the Physical collection.</summary>
[BsonCollection("Physical")]
public class PhysicalLookUpEntity : MongoDocument
{
    [BsonElement("CELL")]
    public int Cell { get; set; }

    [BsonElement("CENTROIDEASTING")]
    public decimal CentroidEasting { get; set; }

    [BsonElement("CENTROIDNORTHING")]
    public decimal CentroidNorthing { get; set; }

    [BsonElement("SUMMERRAINFALL")]
    public decimal SummerRainfall { get; set; }

    [BsonElement("ANNUALRAINFALL")]
    public decimal AnnualRainfall { get; set; }

    [BsonElement("ANNUALTEMPERATURE")]
    public decimal AnnualTemperature { get; set; }

    [BsonElement("JanuaryTemperature")]
    public decimal JanuaryTemperature { get; set; }

    [BsonElement("FebruaryTemperature")]
    public decimal FebruaryTemperature { get; set; }

    [BsonElement("MarchTemperature")]
    public decimal MarchTemperature { get; set; }

    [BsonElement("AprilTemperature")]
    public decimal AprilTemperature { get; set; }

    [BsonElement("MayTemperature")]
    public decimal MayTemperature { get; set; }

    [BsonElement("JuneTemperature")]
    public decimal JuneTemperature { get; set; }

    [BsonElement("JulyTemperature")]
    public decimal JulyTemperature { get; set; }

    [BsonElement("AugustTemperature")]
    public decimal AugustTemperature { get; set; }

    [BsonElement("SeptemberTemperature")]
    public decimal SeptemberTemperature { get; set; }

    [BsonElement("OctoberTemperature")]
    public decimal OctoberTemperature { get; set; }

    [BsonElement("NovemberTemperature")]
    public decimal NovemberTemperature { get; set; }

    [BsonElement("DecemberTemperature")]
    public decimal DecemberTemperature { get; set; }

    [BsonElement("JanuaryRainfall")]
    public decimal JanuaryRainfall { get; set; }

    [BsonElement("FebruaryRainfall")]
    public decimal FebruaryRainfall { get; set; }

    [BsonElement("MarchRainfall")]
    public decimal MarchRainfall { get; set; }

    [BsonElement("AprilRainfall")]
    public decimal AprilRainfall { get; set; }

    [BsonElement("MayRainfall")]
    public decimal MayRainfall { get; set; }

    [BsonElement("JuneRainfall")]
    public decimal JuneRainfall { get; set; }

    [BsonElement("JulyRainfall")]
    public decimal JulyRainfall { get; set; }

    [BsonElement("AugustRainfall")]
    public decimal AugustRainfall { get; set; }

    [BsonElement("SeptemberRainfall")]
    public decimal SeptemberRainfall { get; set; }

    [BsonElement("OctoberRainfall")]
    public decimal OctoberRainfall { get; set; }

    [BsonElement("NovemberRainfall")]
    public decimal NovemberRainfall { get; set; }

    [BsonElement("DecemberRainfall")]
    public decimal DecemberRainfall { get; set; }

    [BsonElement("EVENTLAG1")]
    public decimal EventLag1 { get; set; }

    [BsonElement("EVENTLAG2")]
    public decimal EventLag2 { get; set; }

    [BsonElement("EVENTLAG3")]
    public decimal EventLag3 { get; set; }

    [BsonElement("EVENTLAG4")]
    public decimal EventLag4 { get; set; }

    [BsonElement("EVENTLAG5")]
    public decimal EventLag5 { get; set; }

    [BsonElement("EVENTLAG6")]
    public decimal EventLag6 { get; set; }
}