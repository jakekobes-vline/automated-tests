namespace AutomatedTesting.Demo.Support;

public class PlaywrightDriver : IDisposable
{
    public IPage Page { get; }
    public IAPIRequestContext ApiContext { get; }
    private readonly IBrowser _browser;
    private readonly IPlaywright _playwright;

    public PlaywrightDriver()
    {
        _playwright = Playwright.CreateAsync().Result;

        _browser = _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        }).Result;

        var context = _browser.NewContextAsync().Result;
        Page = context.NewPageAsync().Result;

        ApiContext = _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            IgnoreHTTPSErrors = true
        }).Result;
    }

    public void Dispose()
    {
        ApiContext.DisposeAsync().AsTask().Wait();
        _browser.DisposeAsync().AsTask().Wait();
        _playwright.Dispose();
    }
}