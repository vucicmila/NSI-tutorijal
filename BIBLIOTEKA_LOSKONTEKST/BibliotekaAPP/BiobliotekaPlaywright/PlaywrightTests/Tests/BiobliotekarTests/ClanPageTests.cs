using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class ClanPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static int _testBrojClanskeKarte = 0;

    private async Task LoginAndGoToClanovi()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-clanovi-link").ClickAsync();
        await _page.WaitForURLAsync("**/clanovi");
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
    public async Task ClanoviPage_Should_Load()
    {
        await LoginAndGoToClanovi();
        await _page.WaitForTimeoutAsync(500);
        Assert.That(await _page.GetByTestId("clan-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Clan_Add_Should_Create_New_Clan()
    {
        await LoginAndGoToClanovi();

        await _page.GetByTestId("clan-add-btn").ClickAsync();

        var testBrojClanskeKarte = _page.GetByTestId("add-clan-broj-clanske-karte");

        await _page.WaitForFunctionAsync(
            "() => document.querySelector('[data-testid=\"add-clan-broj-clanske-karte\"]')?.value?.trim() !== ''"
        );

        var brojClanskeKarte = await testBrojClanskeKarte.InputValueAsync();

        Assert.That(brojClanskeKarte, Is.Not.Empty,
            "Broj članske karte nije generisan nakon otvaranja forme.");

        _testBrojClanskeKarte = int.Parse(brojClanskeKarte);
        
        var ime = _page.GetByTestId("add-clan-ime");
        await ime.FillAsync("Test Clan");

        await _page.GetByTestId("add-clan-email").FillAsync("test@mail.com");
        await _page.GetByTestId("add-clan-telefon").FillAsync("060111222");
        await _page.GetByTestId("add-clan-datum-uclanjenja").FillAsync("2026-01-01");

        await _page.GetByTestId("clanovi-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForSelectorAsync($"[data-testid='clan-edit-btn-{_testBrojClanskeKarte}']");

    }

    [Test, Order(3)]
    public async Task Clan_Obnovi_Clanarinu_Should_Update_Date()
    {
        await LoginAndGoToClanovi();

        var oldDate = await _page.GetByTestId($"clan-clanarina-{_testBrojClanskeKarte}").InnerTextAsync();

        await _page.GetByTestId($"clan-obnovi-btn-{_testBrojClanskeKarte}").ClickAsync();
        await _page.WaitForTimeoutAsync(500);
   
        var newDate = await _page.GetByTestId($"clan-clanarina-{_testBrojClanskeKarte}").InnerTextAsync();
        Assert.That(newDate, Is.Not.EqualTo(oldDate));
    }

    [Test, Order(4)]
    public async Task Clan_Edit_Should_Update_Email_And_Telefon()
    {
        await LoginAndGoToClanovi();

        await _page.GetByTestId($"clan-edit-btn-{_testBrojClanskeKarte}").ClickAsync();

        await _page.GetByTestId($"clan-email-{_testBrojClanskeKarte}").FillAsync("novi@mail.com");
        await _page.GetByTestId($"clan-telefon-{_testBrojClanskeKarte}").FillAsync("061999888");

        await _page.GetByTestId($"clan-save-btn-{_testBrojClanskeKarte}").ClickAsync();

        await _page.WaitForTimeoutAsync(500);
    }

    [Test, Order(5)]
    public async Task Clan_Delete_Should_Remove_Clan()
    {
        await LoginAndGoToClanovi();

        await _page.GetByTestId($"clan-delete-btn-{_testBrojClanskeKarte}").ClickAsync();
        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page.GetByTestId($"clan-edit-btn-{_testBrojClanskeKarte}").IsVisibleAsync();
        Assert.That(exists, Is.False);
    }

    [Test, Order(6)]
    public async Task Clan_Search_By_Karta_With_Iznajmljivanja_Then_Refresh()
    {
        await LoginAndGoToClanovi();

        var cards = _page.Locator("[data-testid^='clan-edit-btn-']");
        await cards.First.WaitForAsync();

        var before = await cards.CountAsync();

        await _page.GetByTestId("clanovi-search-select").SelectOptionAsync("brojClanskeKarte");
        await _page.GetByTestId("clanovi-search-input").FillAsync("2001");
        await _page.GetByTestId("clanovi-search-include-iznajmljivanja").CheckAsync();
        await _page.GetByTestId("clanovi-search-btn").ClickAsync();

        var iznajmljivanja = _page.Locator(".iznajmljivanje-row");
        await _page.WaitForTimeoutAsync(500);
        Assert.That(await iznajmljivanja.CountAsync(), Is.EqualTo(8));

        await _page.GetByTestId("nav-refresh-clanovi").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.EqualTo(before));

        var iznajmljivanjaAfter = await iznajmljivanja.CountAsync();
        Assert.That(iznajmljivanjaAfter, Is.EqualTo(0));
    }

    [Test, Order(7)]
    public async Task Clan_Search_By_Ime_Should_Return_Two()
    {
        await LoginAndGoToClanovi();

        var cards = _page.Locator("[data-testid^='clan-edit-btn-']");
        await cards.First.WaitForAsync();

        await _page.GetByTestId("clanovi-search-select").SelectOptionAsync("imePrezime");
        await _page.GetByTestId("clanovi-search-input").FillAsync("Ra");
        await _page.GetByTestId("clanovi-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.EqualTo(2));

        await _page.GetByTestId("nav-refresh-clanovi").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));

    }


}
