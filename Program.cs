using JobScheduler.DTOs;
using JobScheduler.Services;
using System.ComponentModel.DataAnnotations;
using JobScheduler.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<JobStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.Use(async(context, next) =>
{
    Console.WriteLine($" HTTP Method: {context.Request.Method}");
    Console.WriteLine($" Path: {context.Request.Path}");
    await next();

    Console.WriteLine("endpoint hitted successfully");

});


app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");

        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(new
        {
            status = 500,
            message = "Something went wrong"
        });
    }
});


app.MapGet("/health", ()=>
{
    return "Health: OK";
});

app.MapPost("/jobs", (CreateJobRequest request, JobStore store) =>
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
                    group => group.Select(x => x.ErrorMessage ?? "Invalid value").ToArray()
                )
        );
    }

    // Validate job type
    if (!Enum.TryParse<JobType>(
        request.Type,
        true,
        out var jobType
    ) || !Enum.IsDefined(typeof(JobType), jobType))
    {
        return Results.BadRequest("Invalid job type.");
    }

    var createdJob = store.Add(request);

    return Results.Created($"/jobs/{createdJob.Id}", createdJob);
});


app.MapPatch("/jobs/{id:int}/priority",
    (int id, UpdatePriorityRequest request, JobStore store) =>
{
    if (request.Priority < 1 || request.Priority > 5)
    {
        return Results.BadRequest("Priority must be between 1 and 5.");
    }

    var updated = store.UpdatePriority(id, request.Priority);

    if (!updated)
    {
        return Results.BadRequest(
            "Job not found or job is already running."
        );
    }

    return Results.Ok("Priority updated successfully.");
});

app.MapGet("/jobs", (JobStore store) =>
{
    return Results.Ok(store.GetAll());
});

app.Run();