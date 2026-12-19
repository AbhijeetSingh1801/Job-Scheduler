
using JobScheduler.Enums;
using JobScheduler.Services;
using JobScheduler.Services.Handlers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace JobScheduler.Workers;

public class JobWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JobWorker> _logger;

    public JobWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<JobWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Job Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var jobStore = scope.ServiceProvider
                .GetRequiredService<JobStore>();

            var job = await jobStore.GetNextPendingJobAsync();

            if (job == null)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);

                continue;
            }

            var handlers = scope.ServiceProvider
                .GetServices<IJobHandler>();

            try
            {
                var handler = handlers.FirstOrDefault(
                    h => h.SupportedType == job.Type);

                if (handler == null)
                {
                    throw new InvalidOperationException(
                        $"No handler registered for job type: {job.Type}");
                }

                _logger.LogInformation(
                    "Executing Job {JobId} using {Handler}",
                    job.Id,
                    handler.GetType().Name);

                await handler.ExecuteAsync(job, stoppingToken);

                await jobStore.UpdateStatusAsync(
                    job.Id,
                    JobStatus.Completed);

                _logger.LogInformation(
                    "Job {JobId} completed.",
                    job.Id);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Job {JobId} failed.",
                    job.Id);

                await jobStore.UpdateStatusAsync(
                    job.Id,
                    JobStatus.Failed);
            }
        }
    }
}
