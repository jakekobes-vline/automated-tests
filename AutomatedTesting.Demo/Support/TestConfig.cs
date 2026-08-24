namespace AutomatedTesting.Demo.Support;

public class TestConfig
{
    public string ApiBase { get; set; }
    public string UiBase { get; set; }

    public static TestConfig Load()
    {
        var apiBase = Environment.GetEnvironmentVariable("ApiBase");
        var uiBase = Environment.GetEnvironmentVariable("UiBase");
        return new TestConfig
        {
            ApiBase = string.IsNullOrWhiteSpace(apiBase) ? "https://reqres.in/api" : apiBase,
            UiBase = string.IsNullOrWhiteSpace(uiBase) ? "https://reqres.in" : uiBase
        };
    }
}