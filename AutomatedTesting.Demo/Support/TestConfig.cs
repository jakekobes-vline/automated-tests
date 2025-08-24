namespace AutomatedTesting.Demo.Support;

public class TestConfig
{
    public string ApiBase { get; set; }
    public string UiBase { get; set; }

    public static TestConfig Load()
    {
        return new TestConfig
        {
            ApiBase = Environment.GetEnvironmentVariable("ApiBase") ?? "http://localhost:5001/api",
            UiBase = Environment.GetEnvironmentVariable("UiBase") ?? "http://localhost:5001"
        };
    }
}