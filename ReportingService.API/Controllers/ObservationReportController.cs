using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Controllers;

[ApiController]
[Route("api/report/observations")]
[Authorize(Policy = "ViewDashboard")]
public class ObservationReportController : ControllerBase
{
    private readonly IObservationReportService _service;

    public ObservationReportController(IObservationReportService service)
    {
        _service = service;
    }

    // GET api/report/observations
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET api/report/observations/{observationId}
    [HttpGet("{observationId:int}")]
    public async Task<IActionResult> GetByObservationId(int observationId)
    {
        var result = await _service.GetByObservationIdAsync(observationId);
        return result == null ? NotFound() : Ok(result);
    }

    // GET api/report/observations/audit/{auditId}
    [HttpGet("audit/{auditId:int}")]
    public async Task<IActionResult> GetByAuditId(int auditId)
    {
        var result = await _service.GetByAuditIdAsync(auditId);
        return Ok(result);
    }

    // GET api/report/observations/severity/{severity}
    [HttpGet("severity/{severity}")]
    public async Task<IActionResult> GetBySeverity(ObservationSeverity severity)
    {
        var result = await _service.GetBySeverityAsync(severity);
        return Ok(result);
    }

    // GET api/report/observations/status/{status}
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(ObservationStatus status)
    {
        var result = await _service.GetByStatusAsync(status);
        return Ok(result);
    }

    // GET api/report/observations/overdue
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        var result = await _service.GetOverdueAsync();
        return Ok(result);
    }

    // POST api/report/observations/sync
    // Called by ObservationService to push updated data into ReportingDB
    [Authorize(Policy = "ManagerOrAbove")]
    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] ObservationSummaryDto dto)
    {
        var result = await _service.UpsertAsync(dto);
        return Ok(result);
    }
}
