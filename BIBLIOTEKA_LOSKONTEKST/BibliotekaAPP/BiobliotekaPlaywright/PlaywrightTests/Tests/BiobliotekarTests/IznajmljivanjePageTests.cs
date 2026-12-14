using Microsoft.Playwright;
using NUnit.Framework;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class IznajmljivanjePageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static int _brojClanske = 0;
    private static string _inventarskiBroj = "";
    private static string _datumIznajmljivanja = "";

    private string SanitizeDate(string raw)
    {
        return raw
            .Replace(" ", "_")
            .Replace(".", "")
            .Replace(":", "");
    }


    private async Task LoginAndGoToIznajmljivanja()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-iznajmljivanja-link").ClickAsync();
        await _page.WaitForURLAsync("**/iznajmljivanja");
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
        await LoginAndGoToIznajmljivanja();
        await _page.WaitForTimeoutAsync(500);
        Assert.That(await _page.GetByTestId("iznajmljivanje-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Iznajmljivanje_Add_Should_Create_New()
    {
        await LoginAndGoToIznajmljivanja();

        _brojClanske = 2002;
        _inventarskiBroj = "1011";

        await _page.GetByTestId("iznajmljivanje-add-btn").ClickAsync();

        await _page.GetByTestId("provera-clana-input").FillAsync(_brojClanske.ToString());
        await _page.GetByTestId("provera-clana-btn").ClickAsync();

        await _page.GetByTestId("add-iznajmljivanje-inventarski-broj").FillAsync(_inventarskiBroj);
        await _page.GetByTestId("add-iznajmljivanje-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(1000);

        var firstDate = await _page.Locator("[data-testid^='iznajmljivanje-datum']").First.InnerTextAsync();
        _datumIznajmljivanja = SanitizeDate(firstDate);

        Assert.That(firstDate, Is.Not.Empty);
        
        var key = $"{_brojClanske}-{_inventarskiBroj}-{_datumIznajmljivanja}";
        await _page.WaitForSelectorAsync($"[data-testid='iznajmljivanje-edit-{key}']");
    }

    [Test, Order(3)]
    public async Task Iznajmljivanje_Edit_Should_Update_InventarskiBroj()
    {
        await LoginAndGoToIznajmljivanja();

        var key = $"{_brojClanske}-{_inventarskiBroj}-{_datumIznajmljivanja}";
        await _page.GetByTestId($"iznajmljivanje-edit-{key}").ClickAsync();

        _inventarskiBroj = "1012";
        await _page.GetByTestId("edit-iznajmljivanje-inventarski-broj").FillAsync(_inventarskiBroj);
        await _page.GetByTestId("edit-iznajmljivanje-save-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);
    }

    [Test, Order(4)]
    public async Task Iznajmljivanje_ProduziRok_Should_Update_Date()
    {
        await LoginAndGoToIznajmljivanja();

        var key = $"{_brojClanske}-{_inventarskiBroj}-{_datumIznajmljivanja}";

        var oldDate = await _page.GetByTestId($"iznajmljivanje-rok-{key}").InnerTextAsync();
        await _page.GetByTestId($"iznajmljivanje-btn-produzi-{key}").ClickAsync();
        await _page.WaitForTimeoutAsync(500);
        var newDate = await _page.GetByTestId($"iznajmljivanje-rok-{key}").InnerTextAsync();

        Assert.That(newDate, Is.Not.EqualTo(oldDate));
    }

    [Test, Order(5)]
    public async Task Iznajmljivanje_Vrati_Should_Set_Return_Date()
    {
        await LoginAndGoToIznajmljivanja();

        var key = $"{_brojClanske}-{_inventarskiBroj}-{_datumIznajmljivanja}";

        await _page.GetByTestId($"iznajmljivanje-vrati-{key}").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var returnDate = await _page.GetByTestId($"iznajmljivanje-datum-vracanja-{key}").InnerTextAsync();

        Assert.That(returnDate, Is.EqualTo(DateTime.Today.ToString("dd.MM.yyyy.")));
    }

    [Test, Order(6)]
    public async Task Iznajmljivanje_Delete_Should_Remove_From_List()
    {
        await LoginAndGoToIznajmljivanja();

        var key = $"{_brojClanske}-{_inventarskiBroj}-{_datumIznajmljivanja}";

        await _page.GetByTestId($"iznajmljivanje-delete-{key}").ClickAsync();
        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page.GetByTestId($"iznajmljivanje-edit-{key}").IsVisibleAsync();
        Assert.That(exists, Is.False);
    }

    [Test, Order(7)]
    public async Task Iznajmljivanje_Search_By_BrojClanske_Prekoracena_Should_Return_Two()
    {
        await LoginAndGoToIznajmljivanja();

        var cards = _page.Locator("[data-testid^='iznajmljivanje-edit-']");
        await cards.First.WaitForAsync();

        await _page.GetByTestId("iznajmljivanje-bar-select-tip")
            .SelectOptionAsync(new[] { "Broj članske karte" });

        await _page.GetByTestId("iznajmljivanje-bar-input")
            .FillAsync("2003");

        await _page.GetByTestId("iznajmljivanje-bar-select-filter")
            .SelectOptionAsync(new[] { "Prekoracena" });

        await _page.GetByTestId("iznajmljivanje-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.EqualTo(2));

        await _page.GetByTestId("nav-refresh-iznajmljivanja").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }

    [Test, Order(8)]
    public async Task Iznajmljivanje_Search_By_InventarskiBroj_Sva_Should_Return_Three()
    {
        await LoginAndGoToIznajmljivanja();

        var cards = _page.Locator("[data-testid^='iznajmljivanje-edit-']");
        await cards.First.WaitForAsync();

        await _page.GetByTestId("iznajmljivanje-bar-select-tip")
            .SelectOptionAsync(new[] { "Inventarski broj" });

        await _page.GetByTestId("iznajmljivanje-bar-input")
            .FillAsync("1009");

        await _page.GetByTestId("iznajmljivanje-bar-select-filter")
            .SelectOptionAsync(new[] { "Sva" });

        await _page.GetByTestId("iznajmljivanje-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.EqualTo(3));

        await _page.GetByTestId("nav-refresh-iznajmljivanja").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }

    [Test, Order(9)]
    public async Task Iznajmljivanje_Search_Nevracena_Without_Query_Should_Return_Four()
    {
        await LoginAndGoToIznajmljivanja();

        var cards = _page.Locator("[data-testid^='iznajmljivanje-edit-']");
        await cards.First.WaitForAsync();

        await _page.GetByTestId("iznajmljivanje-bar-input")
            .FillAsync("");

        await _page.GetByTestId("iznajmljivanje-bar-select-filter")
            .SelectOptionAsync(new[] { "Nevracena" });

        await _page.GetByTestId("iznajmljivanje-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();
        Assert.That(afterSearch, Is.EqualTo(4));

        await _page.GetByTestId("nav-refresh-iznajmljivanja").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }




}