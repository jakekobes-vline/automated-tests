namespace AutomatedTesting.Demo.Support;

public class DatabaseReset(string connectionString)
{
    private Respawner _respawner;

    public async Task InitializeAsync()
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            SchemasToInclude = new[] { "dbo" }
        });
    }

    public async Task ResetAsync()
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await _respawner.ResetAsync(conn);
    }

    public async Task SeedAsync()
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        var command = conn.CreateCommand();
        command.CommandText = File.ReadAllText("db/seed.sql");
        await command.ExecuteNonQueryAsync();
    }
}