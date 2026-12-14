using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class KnjigaPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    int n = 0;

    private static string _testKnjigaISBN = "";
    private static string _testKnjigaNaziv = "";
    private static string _testKnjigaNazivIzmenjen = "";

    private async Task LoginAndGoToKnjige()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-knjige-link").ClickAsync();
        await _page.WaitForURLAsync("**/knjige");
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
    public async Task Navigation_To_Knjige_Should_Open_Page()
    {
        await LoginAndGoToKnjige();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("knjige-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Knjiga_Add_Should_Create_New_Knjiga()
    {
        await LoginAndGoToKnjige();

        _testKnjigaNaziv = "Test Knjiga " + DateTime.Now.Ticks;
        _testKnjigaNazivIzmenjen = _testKnjigaNaziv + " IZMENJENA";
        _testKnjigaISBN = "1111111111111";
        await _page.GetByTestId("knjige-add-btn").ClickAsync();

        await _page.GetByTestId("add-knjiga-naziv").FillAsync(_testKnjigaNaziv);
        await _page.GetByTestId("add-knjiga-isbn").FillAsync(_testKnjigaISBN);
        await _page.GetByTestId("add-knjiga-autor").FillAsync("Danilo Kiš");
        await _page.GetByTestId("add-knjiga-zanr").SelectOptionAsync(new[] { "Drama" });
        await _page.GetByTestId("add-knjiga-godina-izdavanja").FillAsync("2023");
        await _page.GetByTestId("add-knjiga-jezik").FillAsync("Srpski");

        await _page.GetByTestId("add-knjiga-confirm").ClickAsync();

        await _page.GetByTestId($"edit-knjiga-naziv-{_testKnjigaISBN}").WaitForAsync();
    }

    [Test, Order(3)]
    public async Task Knjiga_Edit_Should_Update_Knjiga()
    {
        await LoginAndGoToKnjige();

        await _page.GetByTestId($"edit-knjiga-btn-{_testKnjigaISBN}").ClickAsync();

        var nazivInput = _page.GetByTestId($"edit-knjiga-naziv-{_testKnjigaISBN}");

        await nazivInput.ClickAsync();
        await nazivInput.PressAsync("Control+A");
        await nazivInput.FillAsync(_testKnjigaNazivIzmenjen);

        var saveBtn = _page.GetByTestId($"save-knjiga-btn-{_testKnjigaISBN}");
        await saveBtn.ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var value = await nazivInput.InputValueAsync();
        Assert.That(value, Is.EqualTo(_testKnjigaNazivIzmenjen));
    }


    [Test, Order(4)]
    public async Task Knjiga_Delete_Should_Remove_Knjiga()
    {
        await LoginAndGoToKnjige();

        var deleteBtn = _page.GetByTestId($"delete-knjiga-btn-{_testKnjigaISBN}");
        await deleteBtn.ClickAsync();

        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page.GetByTestId($"edit-knjiga-naziv-{_testKnjigaISBN}").IsVisibleAsync();
        Assert.That(exists, Is.False);
    }

    [Test, Order(5)]
    public async Task Knjiga_Search_Then_Refresh_Should_Reset_List()
    {
        await LoginAndGoToKnjige();

        var cards = _page.Locator("[data-testid^='edit-knjiga-naziv']");
        await cards.First.WaitForAsync();

        var before = await cards.CountAsync();

        await _page.GetByTestId("knjige-bar-input").FillAsync("uveoci");
        await _page.GetByTestId("knjige-bar-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.LessThanOrEqualTo(before));

        await _page.GetByTestId("nav-refresh-knjige").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }

    [Test, Order(6)]
    public async Task Knjiga_Search_By_ISBN_With_Primerci_Then_Refresh_Should_Show_Primerci()
    {
        await LoginAndGoToKnjige();

        var cards = _page.Locator("[data-testid^='edit-knjiga-naziv']");
        await cards.First.WaitForAsync();

        var before = await cards.CountAsync();

        await _page.GetByTestId("knjige-bar-select").SelectOptionAsync("ISBN");

        var primerciCheckbox = _page.GetByTestId("knjige-bar-checkbox");
        if (!await primerciCheckbox.IsCheckedAsync())
            await primerciCheckbox.CheckAsync();

        await _page.GetByTestId("knjige-bar-input").FillAsync("9788617181066");

        await _page.WaitForTimeoutAsync(n);

        await _page.GetByTestId("knjige-bar-btn").ClickAsync();

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.LessThanOrEqualTo(before));

        await _page.WaitForSelectorAsync($"[data-testid='edit-knjiga-naziv-9788617181066']", new() { State = WaitForSelectorState.Visible });
        await _page.WaitForTimeoutAsync(n);
        await _page.WaitForSelectorAsync($"[data-testid='knjiga-primerci-9788617181066']", new() { State = WaitForSelectorState.Visible });
        await _page.WaitForTimeoutAsync(n);

        var primerciList = _page.Locator($"[data-testid='knjiga-primerci-9788617181066'] ul > li");
        Assert.That(await primerciList.CountAsync(), Is.GreaterThan(0), "Treba da postoji bar jedan primerak");
        
        await _page.WaitForTimeoutAsync(n);

        await _page.GetByTestId("nav-refresh-knjige").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        await _page.WaitForTimeoutAsync(n);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));

        await _page.WaitForTimeoutAsync(n);

    }



}
