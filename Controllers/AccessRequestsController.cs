using Library.Api.DTO.AccessRequests;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/access-requests")]
public class AccessRequestsController : ControllerBase
{
    private readonly IAccessRequestService _service;
    public AccessRequestsController(IAccessRequestService service) => _service = service;

    [HttpPost]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> Create([FromBody] AccessRequestCreateDto dto)
    {
        var uid = User.FindFirstValue("uid");
        if (string.IsNullOrEmpty(uid)) return Unauthorized();
        var userId = int.Parse(uid);

        return Ok(await _service.CreateAsync(userId, dto));
    }

    [HttpGet("my")]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> GetMy()
    {
        var uid = User.FindFirstValue("uid");
        if (string.IsNullOrEmpty(uid)) return Unauthorized();
        var userId = int.Parse(uid);

        return Ok(await _service.GetByUserAsync(userId));
    }

    [HttpGet("pending")]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> GetPending()
        => Ok(await _service.GetPendingAsync());

    [HttpPut("{id:int}")]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] AccessRequestUpdateDto dto)
    {
        await _service.UpdateStatusAsync(id, dto);
        return NoContent();
    }
}

