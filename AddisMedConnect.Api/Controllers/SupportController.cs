using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AddisMedConnect.Application.DTOs;
using AddisMedConnect.Domain.Entities;
using AddisMedConnect.Infrastructure.Persistence;
using AddisMedConnect.Api.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AddisMedConnect.Api.Controllers;

[ApiController]
[Route("api/support")]
[Produces("application/json")]
public class SupportController : ControllerBase
{
    private readonly AddisDbContext _context;
    private readonly IHubContext<EmergencyHub> _hubContext;

    public SupportController(AddisDbContext context, IHubContext<EmergencyHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    /// <summary>
    /// Public endpoint: Submit a request for staff credentials or IT assistance
    /// </summary>
    [HttpPost("request")]
    [AllowAnonymous]
    [EndpointSummary("Public submission of staff credential or IT support inquiries")]
    public async Task<ActionResult<SupportRequestDto>> SubmitRequest(CreateSupportRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.ContactInfo))
        {
            return BadRequest(new { message = "Full name and contact information are required." });
        }

        var request = new SupportRequest
        {
            FullName = dto.FullName.Trim(),
            ContactInfo = dto.ContactInfo.Trim(),
            RequestedRole = dto.RequestedRole?.Trim() ?? "General",
            HospitalFacility = dto.HospitalFacility?.Trim() ?? "Central Network",
            Message = dto.Message?.Trim() ?? string.Empty,
            Status = SupportRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.SupportRequests.Add(request);
        await _context.SaveChangesAsync();

        var resultDto = new SupportRequestDto(
            request.Id,
            request.FullName,
            request.ContactInfo,
            request.RequestedRole,
            request.HospitalFacility,
            request.Message,
            request.Status.ToString(),
            request.CreatedAt,
            request.ResolvedAt
        );

        // Notify connected administrators via SignalR in real-time
        await _hubContext.Clients.All.SendAsync("NewSupportRequest", resultDto);

        return Ok(resultDto);
    }

    /// <summary>
    /// Admin endpoint: Retrieve all staff support requests
    /// </summary>
    [HttpGet("requests")]
    [Authorize(Roles = "SystemAdmin")]
    [EndpointSummary("Get all support and credential inquiries for the System Admin")]
    public async Task<ActionResult<IEnumerable<SupportRequestDto>>> GetRequests([FromQuery] string? status = null)
    {
        var query = _context.SupportRequests.AsNoTracking();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<SupportRequestStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(r => r.Status == parsedStatus);
        }

        var requests = await query
            .OrderByDescending(r => r.CreatedAt)
            .Take(50)
            .Select(r => new SupportRequestDto(
                r.Id,
                r.FullName,
                r.ContactInfo,
                r.RequestedRole,
                r.HospitalFacility,
                r.Message,
                r.Status.ToString(),
                r.CreatedAt,
                r.ResolvedAt
            ))
            .ToListAsync();

        return Ok(requests);
    }

    /// <summary>
    /// Admin endpoint: Resolve or dismiss a support request
    /// </summary>
    [HttpPut("requests/{id:guid}/status")]
    [Authorize(Roles = "SystemAdmin")]
    [EndpointSummary("Update the status of a support request")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateSupportStatusDto dto)
    {
        var request = await _context.SupportRequests.FindAsync(id);
        if (request == null)
        {
            return NotFound(new { message = "Support request not found." });
        }

        if (Enum.TryParse<SupportRequestStatus>(dto.Status, true, out var newStatus))
        {
            request.Status = newStatus;
            if (newStatus == SupportRequestStatus.Resolved)
            {
                request.ResolvedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Support request marked as {newStatus}." });
        }

        return BadRequest(new { message = "Invalid status specified." });
    }
}

public record UpdateSupportStatusDto(string Status);
