
using System.ComponentModel.DataAnnotations;

namespace MovieDatabase.Data;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "You must enter a title.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genre is required.")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "You haven't entered a year.")]
    [Range(1888, 2100, ErrorMessage = "Enter a valid year.")]
    public int Year { get; set; }
}
