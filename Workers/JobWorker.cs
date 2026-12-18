using JobScheduler.Enums;
using JobScheduler.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace JobScheduler.Workers;

public class JobWorker : BackgroundService {
    private readonly ILogger<JobWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public JobWorker(
        ILogger<JobWorker> logger,
        IServiceScopeFactory scopeFactory
    ){
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken
    ){
        _logger.LogInformation("Job Worker started.");

        while(!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var jobStore = scope.ServiceProvider
                .GetRequiredService<JobStore>();
            
            var job = await jobStore.GetNextPendingJobAsync();

            if(job == null){
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken
                );

                continue;
            }

            try
            {
                _logger.LogInformation(
                    "Execution Job {JobId}: {JobName}",
                    job.Id, 
                    job.Name
                );

                await Task.Delay(
                    TimeSpan.FromSeconds(2),
                    stoppingToken
                );

                await jobStore.UpdateStatusAsync(
                    job.Id,
                    JobStatus.Completed
                );

                _logger.LogInformation("Job {JobId} Completed.", job.Id);

            }catch(Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Job {JobId} failed",
                    job.Id 
                );


                await jobStore.UpdateStatusAsync(
                    job.Id,
                    JobStatus.Failed
                );
            }
        }
    }
}