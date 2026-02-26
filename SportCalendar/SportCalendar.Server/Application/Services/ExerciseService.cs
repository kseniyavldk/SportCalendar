using Microsoft.EntityFrameworkCore;
using SportCalendar.Api.Domain.Entities;
using SportCalendar.Api.Domain.Enums;
using SportCalendar.Api.Infrastructure.Persistence;
using SportCalendar.Application.Interfaces;
using SportCalendar.Server.Application.DTOs;

namespace SportCalendar.Infrastructure.Services;

public class ExerciseService : IExerciseService
{
    private readonly AppDbContext _context;

    public ExerciseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ExerciseDto>> GetAllAsync()
    {
        return await BaseQuery().ToListAsync();
    }

    public async Task<IEnumerable<ExerciseDto>> GetByDateAsync(DateOnly date)
    {
        return await BaseQuery()
            .Where(e => e.Date == date)
            .ToListAsync();
    }

    public async Task<IEnumerable<ExerciseDto>> GetByDateAndStatusAsync(
        DateOnly date,
        ExerciseStatus? status)
    {
        var query = BaseQuery()
            .Where(e => e.Date == date);

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        return await query.ToListAsync();
    }

    public async Task CreateAsync(CreateExerciseDto dto)
    {
        var activityExists = await _context.ActivityTypes
            .AnyAsync(a => a.Id == dto.ActivityTypeId);

        if (!activityExists)
            throw new ArgumentException("Invalid ActivityTypeId");

        var exercise = new Exercise
        {
            Id = Guid.NewGuid(),
            Date = dto.Date,         
            ActivityTypeId = dto.ActivityTypeId,
            Value = dto.Value,
            Status = ExerciseStatus.Planned
        };

        _context.Exercises.Add(exercise);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(Guid id, UpdateStatusDto dto)
    {
        var exercise = await _context.Exercises.FindAsync(id)
            ?? throw new KeyNotFoundException();

        exercise.Status = dto.Status;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var exercise = await _context.Exercises.FindAsync(id)
            ?? throw new KeyNotFoundException();

        _context.Exercises.Remove(exercise);
        await _context.SaveChangesAsync();
    }

    private IQueryable<ExerciseDto> BaseQuery()
    {
        return _context.Exercises
            .Include(e => e.ActivityType)
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Date = e.Date,              
                Value = e.Value,
                Status = e.Status,
                ActivityTypeId = e.ActivityTypeId,
                ActivityTypeName = e.ActivityType.Name,
                Unit = e.ActivityType.Unit
            });
    }
}