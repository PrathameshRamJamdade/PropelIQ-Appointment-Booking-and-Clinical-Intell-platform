using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Controllers;

[ApiController]
[Route("api/report/audits")]
[Authorize(Policy = "ViewDashboard")]
public class AuditReportController : ControllerBase
{
    private readonly IAuditReportService _service;

    public AuditReportController(IAuditReportService service)
    {
        _service = service;
    }

    // GET api/report/audits
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET api/report/audits/{auditId}
    [HttpGet("{auditId:int}")]
    public async Task<IActionResult> GetByAuditId(int auditId)
    {
        var result = await _service.GetByAuditIdAsync(auditId);
        return result == null ? NotFound() : Ok(result);
    }

    // GET api/report/audits/status/{status}
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(AuditStatus status)
    {
        var result = await _service.GetByStatusAsync(status);
        return Ok(result);
    }

    // GET api/report/audits/department/{departmentId}
    [HttpGet("department/{departmentId:int}")]
    public async Task<IActionResult> GetByDepartment(int departmentId)
    {
        var result = await _service.GetByDepartmentIdAsync(departmentId);
        return Ok(result);
    }

    // GET api/report/audits/created-by/{userId}
    [HttpGet("created-by/{userId:int}")]
    public async Task<IActionResult> GetByCreatedByUser(int userId)
    {
        var result = await _service.GetByCreatedByUserIdAsync(userId);
        return Ok(result);
    }

    // POST api/report/audits/sync
    // Called by AuditService to push updated audit data into ReportingDB
    [Authorize(Policy = "ManagerOrAbove")]
    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] AuditSummaryDto dto)
    {
        var result = await _service.UpsertAsync(dto);
        return Ok(result);
    }
}
