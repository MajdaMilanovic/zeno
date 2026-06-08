using Microsoft.AspNetCore.Mvc;

namespace Zenno.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            service = "Zenno.Api",
            utc = DateTime.UtcNow
        });
    }

    [HttpGet("ready")]
    public IActionResult Ready()
    {
        return Ok(new
        {
            ready = true
        });
    }
}
