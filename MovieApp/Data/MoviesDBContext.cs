
using Microsoft.EntityFrameworkCore;
using MovieApp.Models;

namespace MovieApp.Data;

public class MoviesDBContext : DbContext
{
    public MoviesDBContext(DbContextOptions<MoviesDBContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.ToTable("Movies");

            entity.HasKey(m => m.Id);

            entity.Property(m => m.Id)
                .ValueGeneratedOnAdd();

            entity.Property(m => m.Title)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(m => m.Director)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(m => m.DateReleased)
                .IsRequired();
        });
    }
}
