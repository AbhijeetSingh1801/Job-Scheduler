using System.Text.Json;
using JobScheduler.Enums;
using JobScheduler.Models;
using Microsoft.Extensions.Logging;

namespace JobScheduler.Services.Handlers;

public class ReportJobHandler : IJobHandler {
    private readonly ILogger<ReportJobHandler> _logger;

    public ReportJobHandler(
        ILogger<ReportJobHandler> logger
    ){
        _logger = logger;
    }

    public JobType SupportedType => JobType.Report;

    
    public async Task ExecuteAsync(
        Job job,
        CancellationToken cancellationToken)
    {
        var root = job.Payload;

        // Support JSON stored as a string containing JSON.
        if (root.ValueKind == JsonValueKind.String)
        {
            var innerJson = root.GetString();

            if (string.IsNullOrWhiteSpace(innerJson))
            {
                throw new InvalidOperationException(
                    "Report payload cannot be empty.");
            }

            using var document = JsonDocument.Parse(innerJson);
            root = document.RootElement.Clone();
        }

        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException(
                "Report payload must be a JSON object.");
        }

        if (!root.TryGetProperty("reportName", out var nameElement) ||
            !root.TryGetProperty("content", out var contentElement))
        {
            throw new InvalidOperationException(
                "Report payload must contain reportName and content.");
        }

        var reportName = nameElement.GetString();
        var content = contentElement.GetString();

        if (string.IsNullOrWhiteSpace(reportName) ||
            string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException(
                "Report name and content cannot be empty.");
        }

        var directory = Path.Combine(
            AppContext.BaseDirectory, "reports");

        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(
            directory, $"report-{job.Id}.txt");

        var report = $"""
        Report: {reportName}
        Job ID: {job.Id}
        Generated At: {DateTime.UtcNow:O}

        {content}
        """;

        await File.WriteAllTextAsync(
            filePath, report, cancellationToken);

        _logger.LogInformation(
            "Report generated for Job {JobId} at {FilePath}",
            job.Id, filePath);
    }

}