using Library.Api.DTO.Books;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace Library.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _books;
    private readonly IAccessRequestService _accessRequests;
    public BooksController(IBookService books, IAccessRequestService accessRequests)
    {
        _books = books;
        _accessRequests = accessRequests;
    }
    [HttpGet]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> Get([FromQuery] string? title, [FromQuery] string? author, [FromQuery] string? keywords)
        => Ok(await _books.GetAllAsync(title, author, keywords));

    [HttpPost]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> Create([FromBody] BookCreateDto dto)
        => Ok(await _books.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> Update(int id, [FromBody] BookUpdateDto dto)
    {
        await _books.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _books.DeleteAsync(id);
        return NoContent();
    }
    [HttpGet("{id:int}/download")]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> Download(int id)
    {
        var uid = User.FindFirstValue("uid");
        if (string.IsNullOrEmpty(uid)) return Unauthorized();
        var userId = int.Parse(uid);

        var hasAccess = await _accessRequests.HasApprovedAccessAsync(userId, id);
        if (!hasAccess)
            return Forbid("Нет доступа к файлу книги. Запрос должен быть одобрен.");

        var book = await _books.GetByIdAsync(id);
        if (book is null || string.IsNullOrEmpty(book.FilePath))
            return NotFound("Файл книги не найден.");

        var contentType = "application/octet-stream";
        return PhysicalFile(book.FilePath, contentType, Path.GetFileName(book.FilePath));
    }

}

