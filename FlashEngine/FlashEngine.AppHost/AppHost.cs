var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache").WithRedisInsight();

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume() // Persist DB data across container restarts
    .WithPgAdmin();
var db = postgres.AddDatabase("flashsaledb");

var flyway = builder.AddContainer("flyway", "flyway/flyway")
    .WithBindMount("../../db/migrations", "/flyway/sql")
    .WithArgs(
        "-url=jdbc:postgresql://postgres:5432/flashsaledb",
        "-user=postgres",
        $"-password={db.Resource.Parent.PasswordParameter.Value}",
        "-connectRetries=10",
        "migrate"
    )
    .WaitFor(postgres);

var server = builder.AddDotnetProject("server", "../FlashEngine.Server/FlashEngine.Server.csproj")
    .WithReference(cache)
    .WithReference(db)
    .WaitFor(cache)
    .WaitFor(postgres)
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();



builder.Build().Run();
