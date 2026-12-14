using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.OpstiTests;

[NonParallelizable]
public class HomePageTests
{
    private static int n = 0;
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    [SetUp]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions { Headless = false });

        _page = await _browser.NewPageAsync();
        await _page.GotoAsync("http://localhost:5173/");
    }

    [TearDown]
    public async Task TearDown()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Test]
    public async Task Home_Should_Load()
    {
        Assert.That(_page.Url, Is.EqualTo("http://localhost:5173/"));

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Search_By_Title_Should_Show_Results()
    {
        await _page.GetByTestId("search-naslov").FillAsync("Na Drini");

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        var results = await _page.GetByTestId("book-card").CountAsync();

        Assert.That(results, Is.GreaterThan(0));

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Clicking_Details_Should_Open_Book_Modal()
    {
        await _page.GetByTestId("search-naslov").FillAsync("uveoci");
        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        await _page.GetByTestId("book-details-button").First.ClickAsync();

        await _page.WaitForSelectorAsync("[data-testid='bookinfo-overlay']");

        var modalVisible = await _page.GetByTestId("bookinfo-overlay").IsVisibleAsync();

        Assert.That(modalVisible, Is.True);

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Search_By_Author_Should_Show_Results_And_Open_AuthorInfo()
    {
        await _page.GetByTestId("search-autor").FillAsync("Ivo");

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        await _page.GetByTestId("book-autor-link").First.ClickAsync();

        await _page.WaitForSelectorAsync("[data-testid='autor-info-overlay']");

        var visible = await _page.GetByTestId("autor-info-overlay").IsVisibleAsync();
        Assert.That(visible, Is.True);

        await _page.WaitForTimeoutAsync(n);
    }

   [Test]
    public async Task Search_By_Genre_And_Available_Should_Show_Results()
    {
        await _page.WaitForResponseAsync(response =>
            response.Url.Contains("/Zanr/PreuzmiZanrove") && response.Status == 200);

        await _page.GetByTestId("search-zanr").WaitForAsync(new() { Timeout = 15000 });

        await _page.GetByTestId("search-zanr")
            .SelectOptionAsync(new SelectOptionValue { Label = "Drama" });

        await _page.GetByTestId("search-dostupno").CheckAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var cards = _page.GetByTestId("book-card");
        await cards.First.WaitForAsync(new() { Timeout = 15000 });

        var count = await cards.CountAsync();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(count, Is.GreaterThan(0));

        await _page.WaitForTimeoutAsync(n);
    }

 }
