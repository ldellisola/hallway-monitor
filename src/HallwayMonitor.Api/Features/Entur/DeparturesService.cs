using HallwayMonitor.Entur;

namespace HallwayMonitor.Api.Features.Entur;

public class DeparturesService(IServiceProvider serviceProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        do
        {
            using var scope = serviceProvider.CreateScope();
            var enturClient =  scope.ServiceProvider.GetRequiredService<EnturClient>();
            // await RefreshDepartures(enturClient, stoppingToken);
        }
        while(await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RefreshDepartures(EnturClient client)
    {
        
    }
}