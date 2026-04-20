using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ViewDashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    // GET api/dashboard/summary
    // Returns aggregated counts across all entities for the main dashboard panel
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _service.GetDashboardSummaryAsync();
        return Ok(result);
    }
}
