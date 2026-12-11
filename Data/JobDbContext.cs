using JobScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace JobScheduler.Data;

public class JobDbContext : DbContext
{
    public JobDbContext(DbContextOptions<JobDbContext> options)
        : base(options)
    {

    }

    public DbSet<Job> jobs {get; set;}
}