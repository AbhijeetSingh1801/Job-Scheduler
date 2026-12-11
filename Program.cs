
using JobScheduler.DTOs;
using JobScheduler.Services;
using System.ComponentModel.DataAnnotations;
using JobScheduler.Enums;
using JobScheduler.Models;

using JobScheduler.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<JobDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<JobStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Exception middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");

        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = 500;

            await context.Response.WriteAsJsonAsync(new
            {
                status = 500,
                message = "Something went wrong"
            });
        }
    }
});

// Logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"HTTP Method: {context.Request.Method}");
    Console.WriteLine($"Path: {context.Request.Path}");

    await next();

    Console.WriteLine("Endpoint processing completed");
});

// Health
app.MapGet("/health", IResult () =>
{
    return Results.Ok(
        ApiResponse<string>.Ok("Healthy", "Running")
    );
});

// Create job
app.MapPost("/jobs", IResult (CreateJobRequest request, JobStore store) =>
{
    var validationResults = new List<ValidationResult>();

    var isValid = Validator.TryValidateObject(
        request,
        new ValidationContext(request),
        validationResults,
        validateAllProperties: true
    );

    if (!isValid)
    {
        return Results.ValidationProblem(
            validationResults
                .GroupBy(x => x.MemberNames.FirstOrDefault() ?? "")
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(
                        x => x.ErrorMessage ?? "Invalid value"
                    ).ToArray()
                )
        );
    }

    if (!Enum.TryParse<JobType>(
        request.Type,
        true,
        out var jobType
    ) || !Enum.IsDefined(typeof(JobType), jobType))
    {
        return Results.BadRequest(
            ApiResponse<Job>.Fail("Invalid job type.")
        );
    }

    var createdJob = store.Add(request);

    return Results.Created(
        $"/jobs/{createdJob.Id}",
        ApiResponse<Job>.Ok(createdJob, "Job created")
    );
});

// Update priority
app.MapPatch("/jobs/{id:int}/priority",
    IResult (int id, UpdatePriorityRequest request, JobStore store) =>
{
    if (request.Priority < 1 || request.Priority > 5)
    {
        return Results.BadRequest(
            ApiResponse<string>.Fail(
                "Priority must be between 1 and 5."
            )
        );
    }

    var updated = store.UpdatePriority(id, request.Priority);

    if (!updated)
    {
        return Results.BadRequest(
            ApiResponse<string>.Fail(
                "Job not found or job is already running."
            )
        );
    }

    return Results.Ok(
        ApiResponse<string>.Ok(
            "Priority updated successfully.",
            "Updated"
        )
    );
});

// Update status
app.MapPatch("/jobs/{id:int}/status",
    IResult (int id, UpdateStatusRequest request, JobStore store) =>
{
    if (!Enum.TryParse<JobStatus>(
        request.Status,
        true,
        out var jobStatus
    ) || !Enum.IsDefined(typeof(JobStatus), jobStatus))
    {
        return Results.BadRequest(
            ApiResponse<string>.Fail("Invalid job status.")
        );
    }

    var updated = store.UpdateStatus(id, jobStatus);

    if (!updated)
    {
        return Results.BadRequest(
            ApiResponse<string>.Fail(
                "Job not found or invalid status transition."
            )
        );
    }

    return Results.Ok(
        ApiResponse<string>.Ok(
            "Status updated successfully.",
            "Updated"
        )
    );
});

// Get filtered and paginated jobs
app.MapGet("/jobs",
    IResult (
        string? status,
        string? type,
        int? page,
        int? pageSize,
        JobStore store
    ) =>
{
    int currentPage = page ?? 1;
    int currentPageSize = pageSize ?? 10;

    currentPage = currentPage < 1 ? 1 : currentPage;
    currentPageSize = currentPageSize < 1
        ? 10
        : Math.Min(currentPageSize, 100);

    JobStatus? jobStatus = null;
    JobType? jobType = null;

    if (status != null)
    {
        if (!Enum.TryParse<JobStatus>(
            status,
            true,
            out var parsedStatus
        ) || !Enum.IsDefined(typeof(JobStatus), parsedStatus))
        {
            return Results.BadRequest(
                ApiResponse<List<Job>>.Fail("Invalid job status.")
            );
        }

        jobStatus = parsedStatus;
    }

    if (type != null)
    {
        if (!Enum.TryParse<JobType>(
            type,
            true,
            out var parsedType
        ) || !Enum.IsDefined(typeof(JobType), parsedType))
        {
            return Results.BadRequest(
                ApiResponse<List<Job>>.Fail("Invalid job type.")
            );
        }

        jobType = parsedType;
    }

    var jobs = store.GetFilteredJobs(
        jobStatus,
        jobType,
        currentPage,
        currentPageSize
    );

    return Results.Ok(
        ApiResponse<List<Job>>.Ok(jobs, "Jobs found")
    );
});

app.Run();
