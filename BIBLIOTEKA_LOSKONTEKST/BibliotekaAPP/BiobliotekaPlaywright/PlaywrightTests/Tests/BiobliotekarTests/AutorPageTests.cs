using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class AutorPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static string _testAutorIme = "";
    private static string _testAutorImeIzmenjen = "";

    private async Task LoginAndGoToAutori()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-autori-link").ClickAsync();
        await _page.WaitForURLAsync("**/autori");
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
    public async Task Navigation_To_Autori_Should_Open_Page()
    {
        await LoginAndGoToAutori();
         
        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("autor-add-btn").IsVisibleAsync(), Is.True);
       
    }

    [Test, Order(2)]
    public async Task Autor_Add_Should_Create_New_Autor()
    {
        await LoginAndGoToAutori();

        _testAutorIme = "Test Autor " + DateTime.Now.Ticks;
        _testAutorImeIzmenjen = _testAutorIme + " IZMENJEN";

        await _page.GetByTestId("autor-add-btn").ClickAsync();

        await _page.GetByTestId("add-autor-ime").FillAsync(_testAutorIme);
        await _page.GetByTestId("add-autor-drzava").FillAsync("Srbija");
        await _page.GetByTestId("add-autor-datum-rodjenja").FillAsync("1980-01-01");

        await _page.GetByTestId("add-autor-save").ClickAsync();

        await _page.GetByTestId($"autor-card-ime-{_testAutorIme}").WaitForAsync();
    }

    [Test, Order(3)]
    public async Task Autor_Edit_Should_Update_Autor()
    {
        await LoginAndGoToAutori();

        await _page.GetByTestId($"autor-edit-{_testAutorIme}").ClickAsync();

        var input = _page.GetByTestId($"autor-card-ime-{_testAutorIme}");
        await input.ClickAsync();
        await input.PressAsync("Control+A");
        await input.FillAsync(_testAutorImeIzmenjen);

        await _page.GetByTestId($"autor-save-{_testAutorIme}").ClickAsync();

        await _page.GetByTestId($"autor-card-ime-{_testAutorImeIzmenjen}").WaitForAsync();
    }

    [Test, Order(4)]
    public async Task Autor_Delete_Should_Remove_Autor()
    {
        await LoginAndGoToAutori();

        await _page.GetByTestId($"autor-delete-{_testAutorImeIzmenjen}").ClickAsync();

        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page
            .GetByTestId($"autor-card-ime-{_testAutorImeIzmenjen}")
            .IsVisibleAsync();

        Assert.That(exists, Is.False);
    }

    [Test, Order(5)]
    public async Task Autor_Search_Then_Refresh_Should_Reset_List()
    {
        await LoginAndGoToAutori();

        var cards = _page.Locator("[data-testid^='autor-card-ime-']");
        await cards.First.WaitForAsync();

        var before = await cards.CountAsync();

        await _page.GetByTestId("autor-search-input").FillAsync("Ivo");
        await _page.GetByTestId("autor-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterSearch = await cards.CountAsync();

        Assert.That(afterSearch, Is.LessThanOrEqualTo(before));

        await _page.GetByTestId("nav-refresh-autori").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();

        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(afterSearch));
    }
}
