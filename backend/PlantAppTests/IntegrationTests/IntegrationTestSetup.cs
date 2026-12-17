using Microsoft.EntityFrameworkCore;
using Npgsql;
using NUnit.Framework.Internal;
using PlantApp.Data;
using Respawn;
using Respawn.Graph;
using Testcontainers.PostgreSql;

namespace PlantAppTests.IntegrationTests;

[SetUpFixture]
public class IntegrationTestSetup
{
    public static PostgreSqlContainer Container { get; private set; } = null!;
    public static ApiFactory Factory { get; private set; } = null!;
    public static HttpClient Client { get; private set; } = null!;
    public static Respawner Respawner { get; private set; } = null!;


    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        Container = new PostgreSqlBuilder("postgres:18")
            .WithDatabase("plantApp_db_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await Container.StartAsync();

        var connectionString = Container.GetConnectionString();

        // runs migrations before starting the application
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using (var migrationContext = new AppDbContext(options))
        {
            await migrationContext.Database.MigrateAsync();
        }

        Factory = new ApiFactory(connectionString);
        Client = Factory.CreateClient();      

        await using var connection = new NpgsqlConnection(Container.GetConnectionString());
        await connection.OpenAsync();

        Respawner = await Respawner.CreateAsync(connection,
            new RespawnerOptions
            {
                DbAdapter = DbAdapter.Postgres,
                WithReseed = true,
                TablesToIgnore = new Table[]
                {
                    new Table("public", "sunlights"),
                    new Table("public", "aspects"),
                    new Table("public", "soils"),
                    new Table("public", "moistures"),
                    new Table("public", "phs"),
                    new Table("public", "exposures"),
                    new Table("public", "habits"),
                    new Table("public", "seasons"),
                    new Table("public", "roles"),
                    new Table("public", "plant_statuses"),
                    new Table("public", "countries"),
                    new Table("public", "exchange_types"),
                    new Table("public", "frequencies"),
                    new Table("public", "hardiness_levels"),
                    new Table("public", "height_types"),
                    new Table("public", "reasons_of_death"),
                    new Table("public", "spreads"),
                    new Table("public", "reminder_types"),
                    new Table("public", "plant_attribute_types"),
                    new Table("public", "time_to_full_height")

                }
            });
    }

    [OneTimeTearDown]
    public async Task GlobalCleanup()
    {
        Client?.Dispose();

        if (Factory != null)
            await Factory.DisposeAsync();

        if (Container != null)
            await Container.DisposeAsync();
    }

}
