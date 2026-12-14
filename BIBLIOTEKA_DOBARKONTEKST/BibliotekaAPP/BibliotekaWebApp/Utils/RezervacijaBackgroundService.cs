using Models;

namespace BibliotekaWebApp.Utils
{
    public class RezervacijaBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RezervacijaBackgroundService> _logger;

        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

        public RezervacijaBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<RezervacijaBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Odmah po pokretanju aplikacije obradi rezervacije koje su istekle dok je aplikacija bila zaustavljena.
            await ObradiAsync(stoppingToken);

            using var timer = new PeriodicTimer(Interval);

            while (!stoppingToken.IsCancellationRequested
                   && await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ObradiAsync(stoppingToken);
            }
        }

        private async Task ObradiAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<BibliotekaContext>();

                await RezervacijaProcessor.ObradiAsync(context, DateTime.Now, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Aplikacija se zaustavlja.
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Greška prilikom automatske obrade rezervacija.");
            }
        }
    }
}
