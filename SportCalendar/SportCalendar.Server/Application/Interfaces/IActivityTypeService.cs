using SportCalendar.Application.DTOs;

namespace SportCalendar.Application.Interfaces;

public interface IActivityTypeService
{
    Task<IEnumerable<ActivityTypeDto>> GetAllAsync();
}