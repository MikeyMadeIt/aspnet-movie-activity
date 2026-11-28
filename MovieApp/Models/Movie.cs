
using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Director { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateReleased { get; set; }
}
