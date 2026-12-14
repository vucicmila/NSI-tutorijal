using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Models;

[TestFixture]
public class FactorySmokeTests
{
    [Test]
    public void Application_UsesInMemoryDatabase()
    {
        using var factory = new CustomWebApplicationFactory();

        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        Assert.That(
            context.Database.ProviderName,
            Is.EqualTo("Microsoft.EntityFrameworkCore.InMemory")
        );
    }

    [Test]
    public void Factory_UsesConfiguredFakeTimeProvider()
    {
        var timeFixture = new FakeTimeProviderFixture();

        using var factory = new CustomWebApplicationFactory(timeFixture);

        var appTimeProvider =
            factory.Services.GetRequiredService<TimeProvider>();

        Assert.That(
            appTimeProvider,
            Is.SameAs(timeFixture.TimeProvider)
        );

        timeFixture.Advance(TimeSpan.FromDays(3));

        Assert.That(
            appTimeProvider.GetLocalNow(),
            Is.EqualTo(timeFixture.TimeProvider.GetLocalNow())
        );
    }
}
