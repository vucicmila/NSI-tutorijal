using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace PlaywrightTests.Tests.BibliotekarTests;

[NonParallelizable]
public class PrimerakPageTests
{
    private IPlaywright _playwright;
    private IBrowser _browser;
    private IPage _page;

    private static string _testInventarskiBroj = "";
    private static string _testIsbn = "9788617181035";

    private async Task LoginAndGoToPrimerci()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("nav-primerci-link").ClickAsync();
        await _page.WaitForURLAsync("**/primerci");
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
    public async Task PrimerciPage_Should_Load_Successfully()
    {
        await LoginAndGoToPrimerci();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(await _page.GetByTestId("primerci-add-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Order(2)]
    public async Task Primerak_Add_Should_Create_New_Primerak()
    {
        await LoginAndGoToPrimerci();

        await _page.GetByTestId("primerci-add-btn").ClickAsync();

        var inventarskiInput = _page.GetByTestId("add-primerak-inventarskiBroj");

        await _page.WaitForFunctionAsync(
            "() => document.querySelector('[data-testid=\"add-primerak-inventarskiBroj\"]')?.value?.trim() !== ''"
        );

        _testInventarskiBroj = await inventarskiInput.InputValueAsync();

        Assert.That(_testInventarskiBroj, Is.Not.Empty,
            "Inventarski broj nije učitan nakon otvaranja forme.");

        await _page.GetByTestId("add-primerak-status").SelectOptionAsync("0");
        await _page.GetByTestId("add-primerak-datumNabavke").FillAsync("2024-02-01");
        await _page.GetByTestId("add-primerak-isbn").FillAsync(_testIsbn);

        await _page.GetByTestId("add-primerak-save-btn").ClickAsync();

        await _page.WaitForSelectorAsync($"[data-testid='primerak-edit-btn-{_testInventarskiBroj}']");
    }

    [Test, Order(3)]
    public async Task Primerak_Edit_Should_Update_Primerak()
    {
        await LoginAndGoToPrimerci();

        await _page.GetByTestId($"primerak-edit-btn-{_testInventarskiBroj}").ClickAsync();

        var statusSelect = _page.GetByTestId($"primerak-status-{_testInventarskiBroj}");
        await statusSelect.SelectOptionAsync("2");

        await _page.GetByTestId($"primerak-save-btn-{_testInventarskiBroj}").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var statusText = await _page.Locator($":text('Restauracija')").First.IsVisibleAsync();
        Assert.That(statusText, Is.True);
    }

    [Test, Order(4)]
    public async Task Primerak_Delete_Should_Remove_Primerak()
    {
        await LoginAndGoToPrimerci();

        await _page.GetByTestId($"primerak-delete-btn-{_testInventarskiBroj}").ClickAsync();
        await _page.GetByTestId("confirm-delete-yes").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var exists = await _page.GetByTestId($"primerak-edit-btn-{_testInventarskiBroj}").IsVisibleAsync();
        Assert.That(exists, Is.False);
    }

    [Test, Order(5)]
    public async Task Primerak_Search_By_InventarskiBroj_Then_Refresh()
    {
        await LoginAndGoToPrimerci();

        await _page.GetByTestId("primerci-search-select").SelectOptionAsync("Inventarski broj");
        await _page.GetByTestId("primerci-search-input").FillAsync("1001");
        await _page.GetByTestId("primerci-search-btn").ClickAsync();

        await _page.WaitForTimeoutAsync(500);

        var cards = _page.Locator("[data-testid^='primerak-edit-btn-']");
        await cards.First.WaitForAsync();

        await _page.WaitForTimeoutAsync(500);

        Assert.That(await cards.CountAsync(), Is.EqualTo(1));

        await _page.GetByTestId("nav-refresh-primerci").ClickAsync();
        await _page.WaitForTimeoutAsync(500);

        var afterRefresh = await cards.CountAsync();
        Assert.That(afterRefresh, Is.GreaterThanOrEqualTo(1));
    }

    [Test, Order(6)]
    public async Task Primerak_Search_By_ISBN_Then_Refresh()
    {
        await LoginAndGoToPrimerci();

        await _page.GetByTestId("primerci-search-select")
            .SelectOptionAsync("ISBN");

        await _page.GetByTestId("primerci-search-input")
            .FillAsync("9788617181035");

        await _page.GetByTestId("primerci-search-btn")
            .ClickAsync();

        var cards = _page.Locator(
            "[data-testid^='primerak-edit-btn-']"
        );

        await _page.WaitForFunctionAsync(
            "() => document.querySelectorAll(" +
            "'[data-testid^=\"primerak-edit-btn-\"]').length === 2"
        );

        Assert.That(await cards.CountAsync(), Is.EqualTo(2));

        await _page.GetByTestId("nav-refresh-primerci").ClickAsync();

        await _page.WaitForFunctionAsync(
            "() => document.querySelectorAll(" +
            "'[data-testid^=\"primerak-edit-btn-\"]').length >= 2"
        );

        Assert.That(
            await cards.CountAsync(),
            Is.GreaterThanOrEqualTo(2)
        );
    }
}
