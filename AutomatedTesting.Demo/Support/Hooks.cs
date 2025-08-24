namespace AutomatedTesting.Demo.Support;

[Binding]
public sealed class Hooks(PlaywrightDriver driver)
{
    private static DatabaseReset _dbReset;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        //var connString = Environment.GetEnvironmentVariable("DbConnection")
        //                 ?? "Server=localhost,1433;Database=MyAppDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;";

        //_dbReset = new DatabaseReset(connString);
        //await _dbReset.InitializeAsync();
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        //await _dbReset.ResetAsync();
        //await _dbReset.SeedAsync();
    }

    [AfterScenario]
    public void AfterScenario() => driver.Dispose();
}
