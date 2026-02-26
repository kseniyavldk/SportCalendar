using SportCalendar.Api.Domain.Enums;
using SportCalendar.Server.Application.DTOs;

namespace SportCalendar.Application.Interfaces;

public interface IExerciseService
{
    Task<IEnumerable<ExerciseDto>> GetAllAsync();
    Task<IEnumerable<ExerciseDto>> GetByDateAsync(DateOnly date);
    Task<IEnumerable<ExerciseDto>> GetByDateAndStatusAsync(
        DateOnly date,
        ExerciseStatus? status);

    Task CreateAsync(CreateExerciseDto dto);
    Task UpdateStatusAsync(Guid id, UpdateStatusDto dto);
    Task DeleteAsync(Guid id);
}