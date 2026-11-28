using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models;

namespace MovieApp.Controllers;

public class MoviesController : Controller
{
    private readonly MoviesDBContext _context;

    public MoviesController(MoviesDBContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .OrderBy(m => m.Id)
            .ToListAsync();

        return View(movies);
    }
   
    public IActionResult Create()
	{
   		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(Movie movie)
	{
   		if (ModelState.IsValid)
   		{
       		_context.Movies.Add(movie);
       		await _context.SaveChangesAsync();

      		return RedirectToAction(nameof(Index));
   		}

   		return View(movie);
	}

	public async Task<IActionResult> Edit(int? id)
	{
   		if (id == null)
       		return NotFound();

   		var movie = await _context.Movies.FindAsync(id);

   		if (movie == null)
       		return NotFound();

   		return View(movie);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, Movie movie)
	{
   		if (id != movie.Id)
       		return NotFound();

   		if (ModelState.IsValid)
   		{
       		_context.Movies.Update(movie);
       		await _context.SaveChangesAsync();

       		return RedirectToAction(nameof(Index));
   		}

   		return View(movie);
	}

	public async Task<IActionResult> Delete(int? id)
	{
   		if (id == null)
       		return NotFound();

   		var movie = await _context.Movies
       		.FirstOrDefaultAsync(m => m.Id == id);

   		if (movie == null)
       		return NotFound();

   		return View(movie);
	}

	[HttpPost, ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
   		var movie = await _context.Movies.FindAsync(id);

   		if (movie != null)
   		{
       		_context.Movies.Remove(movie);
       		await _context.SaveChangesAsync();
   		}

   		return RedirectToAction(nameof(Index));
	}

	public async Task<IActionResult> Details(int? id)
	{
   		if (id == null)
       		return NotFound();

   		var movie = await _context.Movies
       		.FirstOrDefaultAsync(m => m.Id == id);

   		if (movie == null)
       		return NotFound();

   		return View(movie);
	}
}