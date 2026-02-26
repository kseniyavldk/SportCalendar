using Microsoft.AspNetCore.Mvc;
using SportCalendar.Api.Domain.Enums;
using SportCalendar.Application.Interfaces;
using SportCalendar.Server.Application.DTOs;

namespace SportCalendar.Api.Controllers;

[ApiController]
[Route("api/exercises")]
public class ExercisesController : ControllerBase
{
    private readonly IExerciseService _service;

    public ExercisesController(IExerciseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("bydate")]
    public async Task<IActionResult> GetByDate([FromQuery] DateOnly date)
        => Ok(await _service.GetByDateAsync(date));

    [HttpGet("bydateandstatus")]
    public async Task<IActionResult> GetByDateAndStatus(
        [FromQuery] DateOnly date,
        [FromQuery] ExerciseStatus? status)
        => Ok(await _service.GetByDateAndStatusAsync(date, status));

    [HttpPost]
    public async Task<IActionResult> Create(CreateExerciseDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusDto dto)
    {
        await _service.UpdateStatusAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}