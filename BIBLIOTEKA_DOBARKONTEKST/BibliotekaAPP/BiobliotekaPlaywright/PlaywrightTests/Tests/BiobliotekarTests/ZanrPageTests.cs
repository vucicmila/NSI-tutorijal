using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class ZanrPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static string _testZanrNaziv = "";
    private static string _testZanrNazivIzmenjen = "";

    private async Task LoginAndGoToZanrovi()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-zanrovi-link").ClickAsync();
        await _page.WaitForURLAsync("**/zanrovi");
    }

    [SetUp]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
        _page = await _browser.NewPageAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [Test, Order(1)]
    public async Task Navigation_To_Zanrovi_Should_Open_Page()
    {
        await LoginAndGoToZanrovi();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("zanr-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Zanr_Add_Should_Create_New_Zanr()
    {
        await LoginAndGoToZanrovi();

        _testZanrNaziv = "Test Zanr " + DateTime.Now.Ticks;
        _testZanrNazivIzmenjen = _testZanrNaziv + " IZMENJEN";

        await _page.GetByTestId("zanr-add-btn").ClickAsync();
        await _page.GetByTestId("add-zanr-input").FillAsync(_testZanrNaziv);
        await _page.GetByTestId("add-zanr-save").ClickAsync();

        await _page.GetByTestId($"zanr-card-input-{_testZanrNaziv}").WaitForAsync();

        var value = await _page
            .GetByTestId($"zanr-card-input-{_testZanrNaziv}")
            .InputValueAsync();

        Assert.That(value, Is.EqualTo(_testZanrNaziv));
    }

    [Test, Order(3)]
    public async Task Zanr_Edit_Should_Update_Existing_Zanr()
    {
        await LoginAndGoToZanrovi();

        await _page.GetByTestId($"zanr-edit-{_testZanrNaziv}").ClickAsync();

        var input = _page.GetByTestId($"zanr-card-input-{_testZanrNaziv}");
        await input.ClickAsync();
        await input.PressAsync("Control+A");
        await input.FillAsync(_testZanrNazivIzmenjen);

        await _page.GetByTestId($"zanr-save-{_testZanrNaziv}").ClickAsync();

        await _page
            .GetByTestId($"zanr-card-input-{_testZanrNazivIzmenjen}")
            .WaitForAsync();

        var value = await _page
            .GetByTestId($"zanr-card-input-{_testZanrNazivIzmenjen}")
            .InputValueAsync();

        Assert.That(value, Is.EqualTo(_testZanrNazivIzmenjen));
    }

    [Test, Order(4)]
    public async Task Zanr_Delete_Should_Remove_Zanr()
    {
        await LoginAndGoToZanrovi();

        await _page.GetByTestId($"zanr-delete-{_testZanrNazivIzmenjen}").ClickAsync();

        await _page.GetByText("Da li ste sigurni").WaitForAsync();
        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page
            .GetByTestId($"zanr-card-input-{_testZanrNazivIzmenjen}")
            .IsVisibleAsync();

        Assert.That(exists, Is.False);
    }

    [Test, Order(5)]
    public async Task Zanr_Search_Then_Refresh_Should_Reset_List_Using_Count_Approach()
    {
        await LoginAndGoToZanrovi();

        var cards = _page.Locator("[data-testid^='zanr-card-input-']");

        await cards.First.WaitForAsync();

        var allBefore = await cards.CountAsync();
        Assert.That(allBefore, Is.GreaterThan(0));

        await _page.GetByTestId("zanr-search-input").FillAsync("Drama");
        await _page.GetByTestId("zanr-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(afterSearch, Is.LessThanOrEqualTo(allBefore));

        await _page.GetByTestId("zanr-card-input-Drama").WaitForAsync();

        await _page.GetByTestId("nav-refresh-zanrovi").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(afterRefresh, Is.GreaterThan(afterSearch));
    }

}
