namespace AutomatedTesting.Demo.Steps;

[Binding]
public class UserLoginSteps
{
    private readonly PlaywrightDriver _driver;
    private readonly TestConfig _config;
    private IAPIResponse _apiResponse;
    private IPage _page;
    private string _username;
    private string _password;

    public UserLoginSteps(PlaywrightDriver driver, TestConfig config)
    {
        _driver = driver;
        _config = config;
        _page = _driver.Page;
    }

    [Given(@"the API is running")]
    public void GivenTheApiIsRunning()
    {
        _config.ApiBase.ShouldNotBeNullOrWhiteSpace();
    }

    [Given(@"the UI is available")]
    public void GivenTheUiIsAvailable()
    {
        _config.UiBase.ShouldNotBeNullOrWhiteSpace();
    }

    [Given(@"a new user is created")]
    public async Task GivenANewUserIsCreated()
    {
        var faker = new Faker();
        _username = faker.Internet.UserName();
        _password = faker.Internet.Password();

        var response = await _driver.ApiContext.PostAsync($"{_config.ApiBase}/users",
            new APIRequestContextOptions { DataObject = new { username = _username, password = _password } });

        response.Status.ShouldBeOneOf(200, 201);
    }

    [When(@"the user logs in via the API")]
    public async Task WhenTheUserLogsIn()
    {
        _apiResponse = await _driver.ApiContext.PostAsync($"{_config.ApiBase}/login",
            new APIRequestContextOptions { DataObject = new { username = _username, password = _password } });
    }

    [When(@"the user attempts login with wrong password")]
    public async Task WhenTheUserAttemptsWrongPassword()
    {
        _apiResponse = await _driver.ApiContext.PostAsync($"{_config.ApiBase}/login",
            new APIRequestContextOptions { DataObject = new { username = _username, password = "badpass" } });
    }

    [Then(@"the API should return (.*) (.*)")]
    public void ThenTheApiShouldReturn(int statusCode, string _)
    {
        ((int)_apiResponse.Status).ShouldBe(statusCode);
    }

    [Then(@"the UI should display the dashboard with the user’s name")]
    public async Task ThenTheUIDisplaysDashboard()
    {
        await _page.GotoAsync($"{_config.UiBase}/dashboard");
        var title = await _page.InnerTextAsync("h1");
        title.ShouldContain(_username);
    }

    [Then(@"the UI should display an error message ""(.*)""")]
    public async Task ThenTheUIDisplaysError(string expectedError)
    {
        await _page.GotoAsync($"{_config.UiBase}/login");
        var error = await _page.InnerTextAsync(".error-message");
        error.ShouldBe(expectedError);
    }
}