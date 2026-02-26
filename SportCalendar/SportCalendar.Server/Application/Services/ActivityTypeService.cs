using Microsoft.EntityFrameworkCore;
using SportCalendar.Api.Infrastructure.Persistence;
using SportCalendar.Application.DTOs;
using SportCalendar.Application.Interfaces;

namespace SportCalendar.Infrastructure.Services;

public class ActivityTypeService : IActivityTypeService
{
    private readonly AppDbContext _context;

    public ActivityTypeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ActivityTypeDto>> GetAllAsync()
    {
        return await _context.ActivityTypes
            .Select(a => new ActivityTypeDto
            {
                Id = a.Id,
                Name = a.Name,
                Unit = a.Unit
            })
            .ToListAsync();
    }
}