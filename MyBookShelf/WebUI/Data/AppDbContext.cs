using Microsoft.EntityFrameworkCore;
using MyBookShelf.WebUI.Models;

namespace MyBookShelf.WebUI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();

        book.ToTable("books");
        book.HasKey(b => b.Id);
        book.Property(b => b.Id).HasColumnName("id");
        book.Property(b => b.Title).HasColumnName("title").IsRequired().HasMaxLength(300);
        book.Property(b => b.Author).HasColumnName("author").IsRequired().HasMaxLength(200);
        book.Property(b => b.Category).HasColumnName("category").IsRequired().HasMaxLength(200);
        book.Property(b => b.Isbn).HasColumnName("isbn").IsRequired().HasMaxLength(32);
        book.Property(b => b.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone");
    }
}
