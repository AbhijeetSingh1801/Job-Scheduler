using JobScheduler.Data;
using JobScheduler.Models;
using Microsoft.EntityFrameworkCore;

namespace JobScheduler.Services;

public class ScheduleStore
{
    private readonly JobDbContext _db;
    public ScheduleStore(JobDbContext db)
    {
        _db = db;
    }

    public async Task<JobSchedule> AddAsync(JobSchedule schedule)
    {
        _db.JobSchedules.Add(schedule);
        await _db.SaveChangesAsync();
        return schedule;
    }

    public async Task<List<JobSchedule>> GetAllAsync()
    {
        return await _db.JobSchedules
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<bool> UpdateActiveStatusAsync(int id, bool isActive)
    {
        var schedule = await _db.JobSchedules
            .FirstOrDefaultAsync(s => s.Id == id);

        if (schedule == null)
            return false;

        schedule.IsActive = isActive;

        await _db.SaveChangesAsync();

        return true;
    }


    public async Task<List<JobSchedule>> GetDueSchedulesAsync()
    {
        var now = DateTime.UtcNow;

        return await _db.JobSchedules
        .Where(s=> s.IsActive 
            && s.NextRunAt != null 
            && s.NextRunAt <= now
        )
        .OrderBy(s => s.NextRunAt)
        .ToListAsync();
    }
}