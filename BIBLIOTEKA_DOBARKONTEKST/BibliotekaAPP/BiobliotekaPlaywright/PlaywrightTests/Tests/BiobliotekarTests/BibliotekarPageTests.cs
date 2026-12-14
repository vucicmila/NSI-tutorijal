using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class BibliotekarPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static int _testJbr;
    private static string _testIme = "";
    private static string _testImeIzmenjen = "";

    private async Task LoginAndGoToBibliotekari()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-bibliotekari-link").ClickAsync();
        await _page.WaitForURLAsync("**/bibliotekari");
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
    public async Task Navigation_To_Bibliotekari_Should_Open_Page()
    {
        await LoginAndGoToBibliotekari();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("bibliotekar-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Bibliotekar_Add_Should_Create_New_Bibliotekar()
    {
        await LoginAndGoToBibliotekari();

        _testIme = "Test Bibliotekar " + DateTime.Now.Ticks;
        _testImeIzmenjen = _testIme + " IZMENJEN";

        await _page.GetByTestId("bibliotekar-add-btn").ClickAsync();

        var jbrInput = _page.GetByTestId("add-bibliotekar-jbr");

        await _page.WaitForFunctionAsync(
            "() => document.querySelector('[data-testid=\"add-bibliotekar-jbr\"]')?.value !== ''"
        );

        _testJbr = int.Parse(await jbrInput.InputValueAsync());


        //_testJbr = int.Parse(await _page.GetByTestId("add-bibliotekar-jbr").InputValueAsync());

        await _page.GetByTestId("add-bibliotekar-ime").FillAsync(_testIme);
        await _page.GetByTestId("add-bibliotekar-jmbg").FillAsync("1234567890123");
        await _page.GetByTestId("add-bibliotekar-datum-rodjenja").FillAsync("1990-01-01");
        await _page.GetByTestId("add-bibliotekar-pol").SelectOptionAsync("M");
        await _page.GetByTestId("add-bibliotekar-grad").FillAsync("Novi Sad");
        await _page.GetByTestId("add-bibliotekar-adresa").FillAsync("Ulica 1");
        await _page.GetByTestId("add-bibliotekar-datum-zaposljenja").FillAsync("2022-01-01");
        await _page.GetByTestId("add-bibliotekar-plata").FillAsync("70000");
        await _page.GetByTestId("add-bibliotekar-telefon").FillAsync("0645566333");
        await _page.GetByTestId("add-bibliotekar-email").FillAsync($"test{DateTime.Now.Ticks}@mail.com");
        await _page.GetByTestId("add-bibliotekar-lozinka").FillAsync("test123");

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId("add-bibliotekar-save").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId($"bibliotekar-card-ime-{_testJbr}").WaitForAsync();
    }

    [Test, Order(3)]
    public async Task Bibliotekar_Edit_Should_Update_Bibliotekar()
    {
        await LoginAndGoToBibliotekari();

        await _page.GetByTestId($"bibliotekar-edit-{_testJbr}").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var input = _page.GetByTestId($"bibliotekar-card-ime-{_testJbr}");
        await input.ClickAsync();
        await input.PressAsync("Control+A");
        await input.FillAsync(_testImeIzmenjen);

        await _page.WaitForTimeoutAsync(500);

        await _page.GetByTestId($"bibliotekar-save-{_testJbr}").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var value = await _page.GetByTestId($"bibliotekar-card-ime-{_testJbr}").InputValueAsync();
        Assert.That(value, Is.EqualTo(_testImeIzmenjen));
    }

    [Test, Order(4)]
    public async Task Bibliotekar_Delete_Should_Remove_Bibliotekar()
    {
        await LoginAndGoToBibliotekari();

        await _page.GetByTestId($"bibliotekar-delete-{_testJbr}").ClickAsync();
        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page
            .GetByTestId($"bibliotekar-card-ime-{_testJbr}")
            .IsVisibleAsync();

        Assert.That(exists, Is.False);
    }

    [Test, Order(5)]
    public async Task Bibliotekar_Search_By_JBR_And_Refresh_Should_Reset_List()
    {
        await LoginAndGoToBibliotekari();

        var cards = _page.Locator("[data-testid^='bibliotekar-card-ime-']:visible");
        await cards.First.WaitForAsync();

        var before = await cards.CountAsync();
        Assert.That(before, Is.GreaterThan(1));

        await _page.GetByTestId("bibliotekar-search-input").FillAsync("1002");
        await _page.GetByTestId("bibliotekar-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500); 

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.LessThanOrEqualTo(before));

        await _page.GetByTestId("nav-refresh-bibliotekari").ClickAsync();
        await _page.WaitForTimeoutAsync(500); 

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }


}
