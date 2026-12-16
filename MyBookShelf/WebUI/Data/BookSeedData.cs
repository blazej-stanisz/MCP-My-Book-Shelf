using MyBookShelf.WebUI.Models;

namespace MyBookShelf.WebUI.Data;

/// <summary>
/// One book in the start-up seed. Publisher and year identify the exact Polish edition
/// an ISBN belongs to; they are kept here for verification only and are not stored in the database.
/// </summary>
public sealed record BookSeed(string Title, string Author, string Category, string Isbn, string Publisher, int Year);

/// <summary>
/// The books inserted when the database is empty, so every fresh database container
/// starts with the shelf filled in.
/// </summary>
public static class BookSeedData
{
    public static IReadOnlyList<BookSeed> Books { get; } =
    [
        new("Nowy wspaniały świat", "Aldous Huxley", "Dystopia / Science Fiction", "9788328722941", "Muza", 2022),
        new("21 lekcji na XXI wiek", "Yuval Noah Harari", "Esej / Historia / Nauki społeczne", "9788308089064", "Wydawnictwo Literackie", 2026),
        new("David Copperfield", "Charles Dickens", "Powieść klasyczna", "9788383570167", "Filia", 2023),
        new("Sapiens. Od zwierząt do bogów", "Yuval Noah Harari", "Historia / Popularnonaukowa", "9788308083697", "Wydawnictwo Literackie", 2024),
        new("Homo deus. Krótka historia jutra", "Yuval Noah Harari", "Popularnonaukowa / Futurologia", "9788308088456", "Wydawnictwo Literackie", 2026),
        new("Opowieść o dwóch miastach", "Charles Dickens", "Powieść historyczna", "9788382025705", "Zysk i S-ka", 2022),
        new("Oliver Twist", "Charles Dickens", "Powieść społeczno-obyczajowa", "9788382890938", "Świat Książki", 2024),
        new("Pani Bovary", "Gustave Flaubert", "Powieść obyczajowa", "9788367948036", "Officyna", 2024),
        new("Stoner", "John Williams", "Powieść obyczajowa", "9788396674821", "Filtry", 2023)
    ];

    public static List<Book> CreateBooks()
    {
        var now = DateTime.UtcNow;
        return Books
            .Select(seed => new Book
            {
                Title = seed.Title,
                Author = seed.Author,
                Category = seed.Category,
                Isbn = seed.Isbn,
                CreatedAt = now
            })
            .ToList();
    }
}
