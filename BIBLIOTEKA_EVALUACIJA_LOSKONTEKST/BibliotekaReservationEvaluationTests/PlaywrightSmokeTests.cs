using BibliotekaReservationEvaluationTests.Infrastructure;
using Microsoft.Playwright;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class PlaywrightFixtureSmokeTests
{
    private PlaywrightFixture _fixture = null!;
    private IPage _page = null!;

    [SetUp]
    public async Task Setup()
    {
        _fixture = new PlaywrightFixture();
        await _fixture.StartAsync();

        _page = _fixture.Page;
    }

    [TearDown]
    public async Task TearDown()
    {
        await _fixture.DisposeAsync();
    }

    [Test]
    [Timeout(60000)]
    public async Task PlaywrightFixture_Should_Open_Library_HomePage()
    {
        await _page.GotoAsync(
            PlaywrightFixture.FrontendBaseUrl
        );

        await _page.Locator("body").WaitForAsync();

        Assert.Multiple(() =>
        {
            Assert.That(
                _page.Url,
                Is.EqualTo(PlaywrightFixture.FrontendBaseUrl + "/")
            );
        });
    }
}