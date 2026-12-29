using FrameAgricultureApi.Config;
using FrameAgricultureApi.Middleware;
using FrameAgricultureApi.Infrastructure;
using FrameAgricultureApi.Core.Lookups;
using FrameAgricultureApi.Infrastructure.Lookups;
using FrameAgricultureApi.ComponentLogic;
using FrameAgricultureApi.ComponentLogic.CoverCropComponent;
using FrameAgricultureApi.ComponentLogic.FertiliserApplication;
using FrameAgricultureApi.Utils;
using FrameAgricultureApi.Utils.Http;
using FrameAgricultureApi.Utils.Mongo;
using System.Diagnostics.CodeAnalysis;
using FrameAgricultureApi.Utils.Logging;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Serilog;
using Asp.Versioning;
using Scalar.AspNetCore;
using System.Globalization;
using System.Threading.RateLimiting;
using System.Text.Json.Serialization;
using System.Reflection;

var app = BuildApp(args);
// Build-time OpenAPI generation needs endpoint metadata without seeding MongoDB.
if (Assembly.GetEntryAssembly()?.GetName().Name != "GetDocument.Insider")
{
    await app.Services.GetRequiredService<MongoDbSeeder>().SeedAsync();
}
await app.RunAsync();

[ExcludeFromCodeCoverage]
static WebApplication BuildApp(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);

    ConfigureHost(builder);
    ConfigureServices(builder);

    var app = builder.Build();

    ConfigureMiddleware(app);
    ConfigureEndpoints(app);

    return app;
}

[ExcludeFromCodeCoverage]
static void ConfigureHost(WebApplicationBuilder builder)
{
    builder.Host.UseSerilog(CdpLogging.Configuration);
}

[ExcludeFromCodeCoverage]
static void ConfigureServices(WebApplicationBuilder builder)
{
    var services = builder.Services;
    var configuration = builder.Configuration;

    // Trust material must be loaded before anything creates outbound connections.
    services.LoadCustomTrustStoreFromEnvironment();

    services.AddProblemDetails();
    services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false));
        });
    services.AddOpenApi("v0");

    services.AddApiVersioning(options =>
    {
        options.AssumeDefaultVersionWhenUnspecified = false;
        options.ReportApiVersions = true;
        options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
    }).AddMvc().AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'V";
    });

    services.AddHttpContextAccessor();
    services.AddScoped<CoverCropsComponent>();
    services.AddScoped<FertiliserApplicationComponent>();
    services.AddScoped<CoverCropInputLookup>();
    services.AddScoped<FertiliserApplicationInputLookup>();

    ConfigureHeaderPropagation(services, configuration);
    ConfigureHttpClients(services);
    ConfigureMongo(services, configuration);
    ConfigureRateLimiting(services, configuration);

    services.AddHealthChecks();
}

[ExcludeFromCodeCoverage]
static void ConfigureRateLimiting(IServiceCollection services, IConfiguration configuration)
{
    var permitLimit = configuration.GetValue("RateLimiting:PermitLimit", 100);
    var windowSeconds = configuration.GetValue("RateLimiting:WindowSeconds", 60);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(permitLimit);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSeconds);

    services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(_ =>
            RateLimitPartition.GetFixedWindowLimiter("global", _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromSeconds(windowSeconds),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

        options.OnRejected = async (context, cancellationToken) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                context.HttpContext.Response.Headers.RetryAfter =
                    Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
            }

            await Results.Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                title: "Too many requests",
                detail: "The request limit has been reached. Please try again later.")
                .ExecuteAsync(context.HttpContext);
        };
    });
}

[ExcludeFromCodeCoverage]
static void ConfigureHeaderPropagation(IServiceCollection services, IConfiguration configuration)
{
    var traceHeader = configuration.GetValue<string>("TraceHeader");

    services.AddHeaderPropagation(options =>
    {
        if (!string.IsNullOrWhiteSpace(traceHeader))
        {
            options.Headers.Add(traceHeader);
        }
    });
}

[ExcludeFromCodeCoverage]
static void ConfigureHttpClients(IServiceCollection services)
{
    services.AddTransient<ProxyHttpMessageHandler>();
}

[ExcludeFromCodeCoverage]
static void ConfigureMongo(IServiceCollection services, IConfiguration configuration)
{

    MongoExtensions.Register();
    MongoConventions.Register();

    services
        .AddOptions<MongoConfig>()
        .Bind(configuration.GetRequiredSection("Mongo"))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    services.AddSingleton<IMongoDbClientFactory, MongoDbClientFactory>();
    services.AddSingleton<IMongoDatabase>(provider =>
    {
        var client = provider.GetRequiredService<IMongoDbClientFactory>().GetClient();
        var config = provider.GetRequiredService<IOptions<MongoConfig>>().Value;
        return client.GetDatabase(config.DatabaseName);
    });
    services.AddSingleton<MongoDbSeeder>();
    services.AddScoped(typeof(IMongoService<>), typeof(FrameAgricultureApi.Infrastructure.MongoService<>));
    services.AddScoped<ICoverCropLookup, MongoCoverCropLookup>();
    services.AddScoped<IFertiliserLookup, MongoFertiliserLookup>();
    services.AddScoped<IPhysicalLookup, MongoPhysicalLookup>();
    services.AddScoped<IFertiliserMitigationLookup, MongoFertiliserMitigationLookup>();
    services.AddScoped<IMitigationConflictLookup, MongoMitigationConflictLookup>();
    services.AddScoped<MitigationConflictValidator>();
}

[ExcludeFromCodeCoverage]
static void ConfigureMiddleware(WebApplication app)
{
    app.UseSerilogRequestLogging();
    app.UseMiddleware<SecurityHeadersMiddleware>();

    app.UseStatusCodePages();
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/error");
    }

    app.UseHeaderPropagation();
    app.UseRouting();
    app.UseRateLimiter();
}

[ExcludeFromCodeCoverage]
static void ConfigureEndpoints(WebApplication app)
{
    app.MapGet("/", () => Results.Redirect("/documentation"))
        .ExcludeFromDescription();

    app.MapOpenApi();
    app.MapScalarApiReference(options => options
        .WithTitle("Frame Agriculture API")
        .AddDocument("v0", "Version 0.0"));

    app.MapGet("/documentation", () => Results.Content(
        """
        <div id="scalar-reference"></div>

        <script type="module">
            import { createApiReference } from
                'https://cdn.jsdelivr.net/npm/@scalar/api-reference/esm.js';

            createApiReference('#scalar-reference', {
                url: '/openapi/v0.json',
                servers: [
                    {
                        url: window.location.origin,
                        description: 'Current environment'
                    }
                ]
            });
        </script>
        """,
        "text/html"))
        .WithName("GetDocumentation")
        .WithTags("Documentation")
        .WithSummary("Serves the API documentation interface");

    app.MapHealthChecks("/health", new HealthCheckOptions()).DisableRateLimiting();

    app.UseStaticFiles();

    app.MapControllers();
}