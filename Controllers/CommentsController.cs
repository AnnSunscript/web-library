using Library.Api.DTO.Comments;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _comments;
    public CommentsController(ICommentService comments) => _comments = comments;

    [HttpGet]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> GetByBook([FromQuery] int bookId)
        => Ok(await _comments.GetByBookAsync(bookId));

    [HttpPost]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> Create([FromBody] CommentCreateDto dto)
    {
        var uid = User.FindFirstValue("uid");
        if (string.IsNullOrEmpty(uid)) return Unauthorized();
        var userId = int.Parse(uid);

        return Ok(await _comments.CreateAsync(userId, dto));
    }
}

