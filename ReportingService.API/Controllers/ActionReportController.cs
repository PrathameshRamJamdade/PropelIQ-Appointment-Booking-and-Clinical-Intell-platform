using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Controllers;

[ApiController]
[Route("api/report/actions")]
[Authorize(Policy = "ViewDashboard")]
public class ActionReportController : ControllerBase
{
    private readonly IActionReportService _service;

    public ActionReportController(IActionReportService service)
    {
        _service = service;
    }

    // GET api/report/actions
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET api/report/actions/{actionId}
    [HttpGet("{actionId:int}")]
    public async Task<IActionResult> GetByActionId(int actionId)
    {
        var result = await _service.GetByActionIdAsync(actionId);
        return result == null ? NotFound() : Ok(result);
    }

    // GET api/report/actions/observation/{observationId}
    [HttpGet("observation/{observationId:int}")]
    public async Task<IActionResult> GetByObservationId(int observationId)
    {
        var result = await _service.GetByObservationIdAsync(observationId);
        return Ok(result);
    }

    // GET api/report/actions/audit/{auditId}
    [HttpGet("audit/{auditId:int}")]
    public async Task<IActionResult> GetByAuditId(int auditId)
    {
        var result = await _service.GetByAuditIdAsync(auditId);
        return Ok(result);
    }

    // GET api/report/actions/assigned-to/{userId}
    [HttpGet("assigned-to/{userId:int}")]
    public async Task<IActionResult> GetByAssignedUser(int userId)
    {
        var result = await _service.GetByAssignedUserIdAsync(userId);
        return Ok(result);
    }

    // GET api/report/actions/status/{status}
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(ActionStatus status)
    {
        var result = await _service.GetByStatusAsync(status);
        return Ok(result);
    }

    // GET api/report/actions/overdue
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
    {
        var result = await _service.GetOverdueAsync();
        return Ok(result);
    }

    // POST api/report/actions/sync
    // Called by ActionService to push updated data into ReportingDB
    [Authorize(Policy = "ManagerOrAbove")]
    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] ActionSummaryDto dto)
    {
        var result = await _service.UpsertAsync(dto);
        return Ok(result);
    }
}
