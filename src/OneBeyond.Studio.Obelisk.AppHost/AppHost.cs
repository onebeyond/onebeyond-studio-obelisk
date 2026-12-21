var builder = DistributedApplication.CreateBuilder(args);

const string project = "OneBeyond.Studio.Obelisk";

// Configuration key the Web API and the Workers both read the database from.
const string connectionStringKey = "ConnectionStrings__ApplicationConnectionString";

var storage = builder
    .AddAzureStorage("storage")
    .RunAsEmulator(azurite =>
    {
        azurite
            .WithBlobPort(10000)
            .WithQueuePort(10001)
            .WithTablePort(10002);

        azurite.WithDataVolume($"{project}-storage-data-volume");
    });

// Runs SQL Server in a container so the solution starts on Windows, macOS and Linux with no
// manually provisioned database. On Apple Silicon this image is amd64 only, so Docker Desktop
// needs Rosetta emulation enabled.
var database = builder
    .AddSqlServer("sql")
    .WithDataVolume($"{project}-sql-data-volume")
    .AddDatabase("obelisk-db", "ObeliskDev");

var workers = builder
    .AddAzureFunctionsProject<Projects.OneBeyond_Studio_Obelisk_Workers>("workers")
    .WithHostStorage(storage)
    .WithEnvironment(connectionStringKey, database)
    .WaitFor(database);

// The Web API has no launchSettings.json, so AddDotnetProject cannot infer any endpoint.
// Declare it explicitly, otherwise WithHttpHealthCheck throws at startup.
var api = builder
    .AddDotnetProject("api", "../OneBeyond.Studio.Obelisk.WebApi/OneBeyond.Studio.Obelisk.WebApi.csproj")
    .WithHttpEndpoint(targetPort: 5080, name: "http")
    // AddDotnetProject does not propagate the host environment, so the API would run as
    // Production and never load appsettings.Development.json.
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("ASPNETCORE_URLS", "http://+:5080")
    .WithHttpHealthCheck("/health/live")
    .WithEnvironment(connectionStringKey, database)
    .WaitFor(storage)
    .WaitFor(database);

await builder.Build().RunAsync();
