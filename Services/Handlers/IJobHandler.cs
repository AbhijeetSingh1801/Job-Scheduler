using JobScheduler.Enums;
using JobScheduler.Models;

namespace JobScheduler.Services.Handlers;

public interface IJobHandler{

    JobType SupportedType {get;}
    Task ExecuteAsync(
        Job job,
        CancellationToken cancellationToken
    );
}