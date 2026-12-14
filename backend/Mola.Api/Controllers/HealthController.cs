using Microsoft.AspNetCore.Mvc;

namespace Mola.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    // Basit sağlık kontrolü — API ayakta mı?
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", service = "Mola.Api", time = DateTimeOffset.UtcNow });
}
