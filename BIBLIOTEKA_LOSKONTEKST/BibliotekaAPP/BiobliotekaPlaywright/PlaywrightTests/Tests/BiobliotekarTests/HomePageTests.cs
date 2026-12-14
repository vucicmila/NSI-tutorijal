using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class HomePageTests
{
    private async Task LoginAsync()
    {
        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("logout-btn").WaitForAsync();
    }

    int n = 0;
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
    public async Task LoggedIn_Librarian_Should_See_Edit_Buttons_On_Home()
    {
       await LoginAsync();

       await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("baseinfo-edit-btn").IsVisibleAsync(), Is.True);
        Assert.That(await _page.GetByTestId("footer-edit-btn").IsVisibleAsync(), Is.True);
    }

    [Test]
    public async Task BaseInfo_Edit_Should_Open_EditMode_Save_And_Restore()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await LoginAsync();

        await _page.GetByTestId("baseinfo-edit-btn").WaitForAsync();

        var originalTitle = await _page.GetByTestId("baseinfo-title").InputValueAsync();

        await _page.GetByTestId("baseinfo-edit-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-title").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-title").PressAsync("Control+A");

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-title").FillAsync("Nova biblioteka");

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-edit-btn").WaitForAsync();

        await Assertions.Expect(_page.GetByTestId("baseinfo-title"))
            .ToHaveValueAsync("Nova biblioteka");

        await _page.GetByTestId("baseinfo-edit-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-title").ClickAsync();
        await _page.GetByTestId("baseinfo-title").PressAsync("Control+A");
        await _page.GetByTestId("baseinfo-title").FillAsync(originalTitle);

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-edit-btn").WaitForAsync();

        var restoredTitle = await _page.GetByTestId("baseinfo-title").InputValueAsync();
        Assert.That(restoredTitle, Is.EqualTo(originalTitle));
    }

    [Test]
    public async Task BaseInfo_EditDescription_Should_Save_And_Restore()
    {
        await LoginAsync();

        await _page.GetByTestId("baseinfo-edit-btn").WaitForAsync();

        var description = _page.GetByTestId("baseinfo-description");

        var original = await description.InputValueAsync();

        await _page.GetByTestId("baseinfo-edit-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await description.ClickAsync();
        await description.PressAsync("Control+A");
        await description.FillAsync("Test opis - promenjeno");

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await Assertions.Expect(description)
            .ToHaveValueAsync("Test opis - promenjeno");

        await _page.GetByTestId("baseinfo-edit-btn").ClickAsync();
        await description.ClickAsync();
        await description.PressAsync("Control+A");
        await description.FillAsync(original);

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("baseinfo-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await Assertions.Expect(description)
            .ToHaveValueAsync(original);
    }


    [Test]
    public async Task Footer_EditEmail_Should_Save_And_Restore()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await LoginAsync();

        await _page.GetByTestId("footer-edit-btn").WaitForAsync();

        var originalEmail = await _page.GetByTestId("footer-email").InputValueAsync();

        await _page.GetByTestId("footer-edit-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("footer-email").FillAsync("test@biblioteka.rs");

        await _page.GetByTestId("footer-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("footer-edit-btn").WaitForAsync();

        var changedEmail = await _page.GetByTestId("footer-email").InputValueAsync();
        Assert.That(changedEmail, Is.EqualTo("test@biblioteka.rs"));

        await Assertions.Expect(_page.GetByTestId("footer-email"))
            .ToHaveValueAsync("test@biblioteka.rs");

        await _page.GetByTestId("footer-edit-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("footer-email").FillAsync(originalEmail);
        await _page.GetByTestId("footer-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("footer-edit-btn").WaitForAsync();

        var restoredEmail = await _page.GetByTestId("footer-email").InputValueAsync();
        Assert.That(restoredEmail, Is.EqualTo(originalEmail));
    }

    [Test]
    public async Task Search_By_Title_Should_Show_Results()
    {
        await LoginAsync();

        await _page.GetByTestId("search-naslov").FillAsync("Pesme");

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        var results = await _page.GetByTestId("book-card").CountAsync();

        Assert.That(results, Is.GreaterThan(0));

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Clicking_Details_Should_Open_Book_Modal()
    {
        await LoginAsync();

        await _page.GetByTestId("search-naslov").FillAsync("Kad mlidijah");
        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        await _page.GetByTestId("book-details-button").First.ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync("[data-testid='bookinfo-overlay']");

        var modalVisible = await _page.GetByTestId("bookinfo-overlay").IsVisibleAsync();

        Assert.That(modalVisible, Is.True);

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Search_By_Author_Should_Show_Results_And_Open_AuthorInfo()
    {
        await LoginAsync();

        await _page.GetByTestId("search-autor").FillAsync("Danilo");

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync("[data-testid='book-card']");

        await _page.GetByTestId("book-autor-link").First.ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync("[data-testid='autor-info-overlay']");

        var visible = await _page.GetByTestId("autor-info-overlay").IsVisibleAsync();
        Assert.That(visible, Is.True);

        await _page.WaitForTimeoutAsync(n);
    }

    [Test]
    public async Task Search_By_Genre_And_Available_Should_Show_Results_And_Refresh_Home()
    {
        await LoginAsync();

        await _page.GetByTestId("search-zanr").WaitForAsync();

        await _page.GetByTestId("search-zanr")
            .SelectOptionAsync(new SelectOptionValue { Label = "Istorijski roman" });

        await _page.GetByTestId("search-dostupno").CheckAsync();

        await _page.GetByTestId("search-button").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var cards = _page.GetByTestId("book-card");
        await cards.First.WaitForAsync();

        var count = await cards.CountAsync();
        Assert.That(count, Is.GreaterThan(0));

        await _page.GetByTestId("nav-refresh-home").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await Assertions.Expect(_page.GetByTestId("search-naslov"))
            .ToHaveValueAsync("");

        await Assertions.Expect(_page.GetByTestId("search-autor"))
            .ToHaveValueAsync("");

        await Assertions.Expect(_page.GetByTestId("search-zanr"))
            .ToHaveValueAsync("");

        await Assertions.Expect(_page.GetByTestId("search-dostupno"))
            .Not.ToBeCheckedAsync();
    }


}
