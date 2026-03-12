using Microsoft.AspNetCore.Mvc;
using PolyHoly.DataLayer;

namespace PolyHoly.API;

[ApiController]
[Route("events")]
public class EventController : Controller
{
    private readonly EventRepository _repository;

    public EventController(EventRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int limit, [FromQuery] int offset = 0)
    {
        return Ok(await _repository.Get(limit, offset));
    }
    
    [HttpGet("{slug}")]
    public async Task<IActionResult> Get(string slug, [FromQuery] int limit, [FromQuery] int offset = 0)
    {
        return Ok(await _repository.Get(slug, limit, offset));
    }
}