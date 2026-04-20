using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Controllers;

[ApiController]
[Route("api/report/approvals")]
[Authorize(Policy = "ViewDashboard")]
public class ApprovalReportController : ControllerBase
{
    private readonly IApprovalReportService _service;

    public ApprovalReportController(IApprovalReportService service)
    {
        _service = service;
    }

    // GET api/report/approvals
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET api/report/approvals/{approvalId}
    [HttpGet("{approvalId:int}")]
    public async Task<IActionResult> GetByApprovalId(int approvalId)
    {
        var result = await _service.GetByApprovalIdAsync(approvalId);
        return result == null ? NotFound() : Ok(result);
    }

    // GET api/report/approvals/entity/{entityType}/{entityId}
    // e.g. GET api/report/approvals/entity/Audit/5
    [HttpGet("entity/{entityType}/{entityId:int}")]
    public async Task<IActionResult> GetByEntity(string entityType, int entityId)
    {
        var result = await _service.GetByEntityAsync(entityType, entityId);
        return Ok(result);
    }

    // GET api/report/approvals/status/{status}
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(ApprovalStatus status)
    {
        var result = await _service.GetByStatusAsync(status);
        return Ok(result);
    }

    // GET api/report/approvals/requested-by/{userId}
    [HttpGet("requested-by/{userId:int}")]
    public async Task<IActionResult> GetByRequestedByUser(int userId)
    {
        var result = await _service.GetByRequestedByUserIdAsync(userId);
        return Ok(result);
    }

    // GET api/report/approvals/pending-count
    // Returns count of pending approvals for badge display
    [HttpGet("pending-count")]
    public async Task<IActionResult> GetPendingCount()
    {
        var count = await _service.GetPendingCountAsync();
        return Ok(new { PendingCount = count });
    }

    // POST api/report/approvals/sync
    // Called by ApprovalService to push updated data into ReportingDB
    [Authorize(Policy = "ManagerOrAbove")]
    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] ApprovalSummaryDto dto)
    {
        var result = await _service.UpsertAsync(dto);
        return Ok(result);
    }
}
