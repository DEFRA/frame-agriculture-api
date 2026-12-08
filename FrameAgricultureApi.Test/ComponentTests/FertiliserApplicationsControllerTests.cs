using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using FrameAgricultureApi.ComponentLogic;
using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Core.Constants;
using FrameAgricultureApi.Core.DataDto;
using FrameAgricultureApi.Core.Enums;
using FrameAgricultureApi.Core.Inputs;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Core.Outputs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FrameAgricultureApi.Test.ComponentTests;

public class FertiliserApplicationsControllerTests
{
    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        return options;
    }

    [Fact]
    public async Task PhysicalInputs_ReturnsGridCellClimate()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        var response = await client.GetAsync("/api/fertiliser-applications/physical-inputs/1?api-version=0.0");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var physical = await response.Content.ReadFromJsonAsync<FertiliserApplicationPhysicalInputLookupOutput>(CreateJsonOptions());
        Assert.NotNull(physical);
        Assert.Equal(1, physical.GridCell);
        Assert.Equal(900m, physical.AnnualAverageRainfall);
        Assert.Equal(12, physical.MonthlyTemperatures.Count);
        Assert.Equal(6, physical.RainfallEventProbabilities.Length);
    }

    [Fact]
    public async Task PhysicalInputs_UnknownGridCell_ReturnsBadRequest()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        var response = await client.GetAsync("/api/fertiliser-applications/physical-inputs/999?api-version=0.0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task EmissionFactors_AcceptsPhysicalResponseAndReturnsProportions()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();
        var request = await CreateFactorsRequest(client);

        var response = await client.PostAsJsonAsync("/api/fertiliser-applications/emission-factors?api-version=0.0",
            request, CreateJsonOptions());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var factors = await response.Content.ReadFromJsonAsync<FertiliserApplicationMitigatedEmissionsFertiliserRequestEmissionFactors>(CreateJsonOptions());
        Assert.NotNull(factors);
        Assert.Equal(0.3m, factors.FracLeach);
        Assert.Equal(0.01m, factors.IpccEf1);
        Assert.Equal(12, factors.NH3_N_MonthlyEmissionFactor.Count);
        Assert.All(factors.NH3_N_MonthlyEmissionFactor.Values, value => Assert.Equal(0.018m, value));
        Assert.True(factors.N2O_N_EmissionFactor > 0m);
    }

    [Fact]
    public async Task EmissionFactors_InvalidMonthKeys_ReturnsBadRequest()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();
        var request = await CreateFactorsRequest(client);
        request.PhysicalInputs.MonthlyTemperatures.Remove(Month.December);

        var response = await client.PostAsJsonAsync("/api/fertiliser-applications/emission-factors?api-version=0.0",
            request, CreateJsonOptions());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("emission-factors")]
    [InlineData("emissions")]
    public async Task MissingRequestFields_ReturnsBadRequest(string resource)
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/fertiliser-applications/{resource}?api-version=0.0", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Emissions_ReturnsCalculatedOutputs()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();

        var response = await client.PostAsJsonAsync("/api/fertiliser-applications/emissions?api-version=0.0",
            CreateEmissionsRequest(), CreateJsonOptions());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var output = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(2m, output.RootElement.GetProperty("direct_N2O_N").GetProperty("value").GetDecimal());
        Assert.Equal(100m, output.RootElement.GetProperty("n_Applied").GetProperty("value").GetDecimal());
    }

    [Fact]
    public async Task Emissions_InvalidMonthKeys_ReturnsBadRequest()
    {
        using var server = CreateServer();
        using var client = server.CreateClient();
        var request = CreateEmissionsRequest();
        request.Inputs.FertiliserApplications.Remove(Month.December);
        request.Inputs.FertiliserApplications[(Month)12] = 0m;

        var response = await client.PostAsJsonAsync("/api/fertiliser-applications/emissions?api-version=0.0",
            request, CreateJsonOptions());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<FertiliserApplicationEmissionFactorsRequest> CreateFactorsRequest(HttpClient client)
    {
        var physical = await client.GetFromJsonAsync<FertiliserApplicationPhysicalInputLookupOutput>(
            "/api/fertiliser-applications/physical-inputs/1?api-version=0.0", CreateJsonOptions());
        return new FertiliserApplicationEmissionFactorsRequest
        {
            PhysicalInputs = physical!,
            FertiliserType = FertiliserType.CalciumAmmoniumNitrate,
            Total_N_Applied = 100m,
            FertiliserApplications = CalculationConstants.MonthsOfYear.ToDictionary(month => month, _ => 0m),
            AlkalineSoil = true
        };
    }

    private static FertiliserApplicationMitigatedEmissionsFertiliserRequest CreateEmissionsRequest()
    {
        var applications = CalculationConstants.MonthsOfYear.ToDictionary(month => month, _ => 0m);
        applications[Month.April] = 100m;
        return new FertiliserApplicationMitigatedEmissionsFertiliserRequest
        {
            Inputs = new FertiliserApplicationMitigatedEmissionsFertiliserRequestInputs
            {
                FertiliserType = FertiliserType.CalciumAmmoniumNitrate,
                FertiliserApplications = applications,
                Total_N_Applied = 100m,
                AcidicSoil = false,
                AnnualAverageRainfall = 900m,
                MonthlyTemperatures = new decimal[12],
                RainfallEventProbabilities = new decimal[6]
            },
            EmissionFactors = new FertiliserApplicationMitigatedEmissionsFertiliserRequestEmissionFactors
            {
                N2O_N_EmissionFactor = 0.02m,
                NH3_N_MonthlyEmissionFactor = CalculationConstants.MonthsOfYear.ToDictionary(month => month, _ => 0.018m),
                IpccEf1 = 0.01m,
                IpccEf4 = 0.014m,
                IpccEf5 = 0.0075m,
                FracLeach = 0.3m,
                NO_N_Ratio = 0.4m,
                N2_N_Ratio = 3m
            },
            MitigationFactors = new FertiliserApplicationMitigatedEmissionsFertiliserRequestMitigationFactors
            {
                NH3_ReductionFactor = 0m,
                N2O_ReductionFactor = 0m,
                LeachingReductionFactor = 0m
            }
        };
    }

    private static TestServer CreateServer()
    {
        var physicalLookup = Substitute.For<IPhysicalLookup>();
        physicalLookup.GetByCell(1).Returns(new PhysicalData { Cell = 1, AnnualRainfall = 900m });
        physicalLookup.GetByCell(999).Returns(_ => throw new InvalidOperationException("Physical lookup not found."));
        var fertiliserLookup = Substitute.For<IFertiliserLookup>();
        fertiliserLookup.GetEmissionFactor("IPCCEF1").Returns(0.01m);
        fertiliserLookup.GetEmissionFactor("IPCCEF4").Returns(0.014m);
        fertiliserLookup.GetEmissionFactor("IPCCEF5").Returns(0.0075m);
        fertiliserLookup.GetEmissionFactor("FracLeach").Returns(0.3m);
        fertiliserLookup.GetEmissionFactor("Ratio_NON").Returns(0.4m);
        fertiliserLookup.GetEmissionFactor("Ratio_N2N").Returns(3m);

        return new TestServer(new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddControllers().AddApplicationPart(typeof(FertiliserApplicationsController).Assembly)
                    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter(allowIntegerValues: false)));
                services.AddApiVersioning(options =>
                {
                    options.AssumeDefaultVersionWhenUnspecified = false;
                    options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
                }).AddMvc();
                services.AddSingleton<IPhysicalLookup>(physicalLookup);
                services.AddSingleton<IFertiliserLookup>(fertiliserLookup);
                services.AddSingleton(Substitute.For<IFertiliserMitigationLookup>());
                services.AddScoped<FertiliserApplicationInputLookup>();
                services.AddScoped<FertiliserApplicationComponent>();
            })
            .Configure(application =>
            {
                application.UseRouting();
                application.UseEndpoints(endpoints => endpoints.MapControllers());
            }));
    }
}