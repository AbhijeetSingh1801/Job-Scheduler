using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace JobScheduler.Workers;

public class JobWorker : BackgroundService {
    private readonly ILogger<JobWorker> _logger;

    public JobWorker(ILogger<JobWorker> logger){
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken
    ){
        _logger.LogInformation("Job Worker started");

        while(!stoppingToken.IsCancellationRequested){
            _logger.LogInformation("Job Worker is checking for pending jobs...");
        }

        await Task.Delay(
            TimeSpan.FromSeconds(5),
            stoppingToken
        );
    }
}