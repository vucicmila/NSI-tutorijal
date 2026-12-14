using Microsoft.Playwright;

namespace BibliotekaReservationEvaluationTests.Infrastructure;

public sealed class PlaywrightFixture : IAsyncDisposable
{
    public const string FrontendBaseUrl = "http://localhost:5173";
    public const string BackendBaseUrl = "http://localhost:5016";

    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public IPage Page { get; private set; } = null!;

    public async Task StartAsync()
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        Page = await _browser.NewPageAsync();

        Page.SetDefaultTimeout(10_000);
        Page.SetDefaultNavigationTimeout(15_000);
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}