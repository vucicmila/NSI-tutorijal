
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Models;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly FakeTimeProviderFixture _timeFixture;
    private readonly TestDatabaseFixture _databaseFixture;

    public FakeTimeProviderFixture TimeFixture => _timeFixture;

    public CustomWebApplicationFactory()
        : this(
            new FakeTimeProviderFixture(),
            new TestDatabaseFixture()
        )
    {
    }

    public CustomWebApplicationFactory(
        FakeTimeProviderFixture timeFixture)
        : this(
            timeFixture,
            new TestDatabaseFixture()
        )
    {
    }

    public CustomWebApplicationFactory(
        FakeTimeProviderFixture timeFixture,
        TestDatabaseFixture databaseFixture)
    {
        _timeFixture = timeFixture;
        _databaseFixture = databaseFixture;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<BibliotekaContext>>();
            services.RemoveAll<BibliotekaContext>();

            services.AddDbContext<BibliotekaContext>(options =>
            {
                options.UseInMemoryDatabase(
                    _databaseFixture.DatabaseName,
                    _databaseFixture.DatabaseRoot
                );
            });

            services.RemoveAll<TimeProvider>();

            services.AddSingleton<TimeProvider>(
                _timeFixture.TimeProvider
            );
        });
    }
}
