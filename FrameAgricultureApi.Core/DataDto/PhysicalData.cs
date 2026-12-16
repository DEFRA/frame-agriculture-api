namespace FrameAgricultureApi.Core.DataDto;

/// <summary>Physical and climate reference values for a grid cell.</summary>
public class PhysicalData
{
    public int Cell { get; init; }

    public decimal CentroidEasting { get; init; }

    public decimal CentroidNorthing { get; init; }

    public decimal SummerRainfall { get; init; }

    public decimal AnnualRainfall { get; init; }

    public decimal AnnualTemperature { get; init; }

    public decimal JanuaryTemperature { get; init; }

    public decimal FebruaryTemperature { get; init; }

    public decimal MarchTemperature { get; init; }

    public decimal AprilTemperature { get; init; }

    public decimal MayTemperature { get; init; }

    public decimal JuneTemperature { get; init; }

    public decimal JulyTemperature { get; init; }

    public decimal AugustTemperature { get; init; }

    public decimal SeptemberTemperature { get; init; }

    public decimal OctoberTemperature { get; init; }

    public decimal NovemberTemperature { get; init; }

    public decimal DecemberTemperature { get; init; }

    public decimal JanuaryRainfall { get; init; }

    public decimal FebruaryRainfall { get; init; }

    public decimal MarchRainfall { get; init; }

    public decimal AprilRainfall { get; init; }

    public decimal MayRainfall { get; init; }

    public decimal JuneRainfall { get; init; }

    public decimal JulyRainfall { get; init; }

    public decimal AugustRainfall { get; init; }

    public decimal SeptemberRainfall { get; init; }

    public decimal OctoberRainfall { get; init; }

    public decimal NovemberRainfall { get; init; }

    public decimal DecemberRainfall { get; init; }

    public decimal EventLag1 { get; init; }

    public decimal EventLag2 { get; init; }

    public decimal EventLag3 { get; init; }

    public decimal EventLag4 { get; init; }

    public decimal EventLag5 { get; init; }

    public decimal EventLag6 { get; init; }
}