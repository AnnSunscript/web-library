using Library.Api.Entities;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    private readonly IBookService _books;

    public IndexModel(IBookService books)
    {
        _books = books;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Book> Books { get; set; } = new();

    public async Task OnGetAsync()
    {
        Books = await _books.GetAllAsync(Search, null, null);
    }
}

