
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieDatabase.Data;

namespace MovieDatabase.Pages;

public class IndexModel : PageModel
{
    private readonly MovieDbContext _context;

    public IndexModel(MovieDbContext context)
    {
        _context = context;
    }

    public IList<Movie> Movies { get; set; } = new List<Movie>();

    [BindProperty(SupportsGet = true)]
    public string? Genre { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Title { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Movies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Genre))
		{
   			query = query.Where(m =>
       			EF.Functions.Like(m.Genre, $"%{Genre}%"));
		}

		if (!string.IsNullOrWhiteSpace(Title))
		{
   			query = query.Where(m =>
       			EF.Functions.Like(m.Title, $"%{Title}%"));
		}

        Movies = await query
            .OrderBy(m => m.Id)
            .ToListAsync();
    }
}
