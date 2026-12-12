using JobScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace JobScheduler.Data;

public class JobDbContext : DbContext
{
    public JobDbContext(DbContextOptions<JobDbContext> options)
        : base(options)
    {
    }

    public DbSet<Job> Jobs
    {
        get { return base.Set<Job>(); }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Job>().ToTable("jobs");
        modelBuilder.Entity<JobSchedule>().ToTable("job_schedules");
    }

    public DbSet<JobSchedule> JobSchedules
    {
        get { return base.Set<JobSchedule>(); }
    }
}
