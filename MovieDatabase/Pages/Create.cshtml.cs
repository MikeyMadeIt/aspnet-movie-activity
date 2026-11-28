
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDatabase.Data;

namespace MovieDatabase.Pages;

public class CreateModel : PageModel
{
    private readonly MovieDbContext _context;

    public CreateModel(MovieDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Movie Movie { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Movies.Add(Movie);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
