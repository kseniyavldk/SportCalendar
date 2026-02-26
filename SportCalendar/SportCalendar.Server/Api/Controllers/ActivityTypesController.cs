using Microsoft.AspNetCore.Mvc;
using SportCalendar.Application.Interfaces;

namespace SportCalendar.Server.Api.Controllers;

[ApiController]
[Route("api/activity-types")]
public class ActivityTypesController : ControllerBase
{
    private readonly IActivityTypeService _service;

    public ActivityTypesController(IActivityTypeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.GetAllAsync());
}