using Microsoft.Playwright;
using NUnit.Framework;

namespace PlaywrightTests.Tests.LoginTests;

[NonParallelizable]
public class LoginPageTests
{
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

    [Test, Timeout(60000)]
    public async Task Login_OpenModal_Should_Show()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();

        await _page.GetByTestId("login-modal").WaitForAsync();
        Assert.That(await _page.GetByTestId("login-modal").IsVisibleAsync(), Is.True);
    }

    [Test, Timeout(60000)]
    public async Task Login_EmptyFields_Should_ShowError()
    {
        await _page.GotoAsync("http://localhost:5173/");
        await _page.GetByTestId("login-btn").ClickAsync();

        await _page.GetByTestId("login-submit").ClickAsync();

        var msg = await _page.GetByTestId("login-error").InnerTextAsync();
        Assert.That(msg, Is.EqualTo("Morate popuniti sva polja!"));
    }

    [Test, Timeout(60000)]
    public async Task Login_InvalidJBR_Should_ShowError()
    {
        await _page.GotoAsync("http://localhost:5173/");
        await _page.GetByTestId("login-btn").ClickAsync();

        await _page.GetByTestId("login-jbr").FillAsync("abc");
        await _page.GetByTestId("login-lozinka").FillAsync("test");
        await _page.GetByTestId("login-submit").ClickAsync();

        var msg = await _page.GetByTestId("login-error").InnerTextAsync();
        Assert.That(msg, Is.EqualTo("Pogrešan JBR ili lozinka!"));
    }

    [Test, Timeout(60000)]
    public async Task Login_ValidCredentials_Should_LoginSuccessfully()
    {
        await _page.GotoAsync("http://localhost:5173/");
        await _page.GetByTestId("login-btn").ClickAsync();

        await _page.GetByTestId("login-jbr").FillAsync("1001"); 
        await _page.GetByTestId("login-lozinka").FillAsync("marko"); 
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("login-modal").WaitForAsync(new() { State = WaitForSelectorState.Detached });

        Assert.That(await _page.GetByTestId("user-name").IsVisibleAsync(), Is.True);
        Assert.That(await _page.GetByTestId("logout-btn").IsVisibleAsync(), Is.True);
    }

    [Test, Timeout(60000)]
    public async Task Logout_Should_Work_On_Different_Pages()
    {
        await _page.GotoAsync("http://localhost:5173/");

        await _page.GetByTestId("login-btn").ClickAsync();
        await _page.GetByTestId("login-jbr").FillAsync("1001");
        await _page.GetByTestId("login-lozinka").FillAsync("marko");
        await _page.GetByTestId("login-submit").ClickAsync();

        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GotoAsync("http://localhost:5173/autori");
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GotoAsync("http://localhost:5173/bibliotekari");
        await _page.GetByTestId("logout-btn").WaitForAsync();

        await _page.GetByTestId("logout-btn").ClickAsync();

        await _page.GetByTestId("login-btn").WaitForAsync();
        Assert.That(await _page.GetByTestId("login-btn").IsVisibleAsync(), Is.True);
    }






}
