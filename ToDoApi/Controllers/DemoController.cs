using Microsoft.AspNetCore.Mvc;
using ToDoApi.Seed;

namespace ToDoApi.Controllers;

[ApiController]
[Route("api/demo")]
public class DemoController : ControllerBase
{
    private readonly DemoDataSeeder _seeder;

    public DemoController(DemoDataSeeder seeder)
    {
        _seeder = seeder;
    }

    [HttpPost("reset")]
    public async Task<IActionResult> ResetDemoData(CancellationToken cancellationToken)
    {
        await _seeder.ResetAsync(cancellationToken);
        return NoContent();
    }
}