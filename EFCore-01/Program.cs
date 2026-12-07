using EFCore_01;
using EFCore_01.Models;
using Microsoft.EntityFrameworkCore;

using var db = new BookstoreContext();

db.Database.Migrate();
Console.WriteLine("Database is ready.\n");

if (!db.Books.Any())
{
    var author = new Author
    {
        FirstName = "George",
        LastName = "Orwell",
        Email = "george.orwell@example.com",
        Biography = "English novelist and essayist.",
        DateOfBirth = new DateTime(1903, 6, 25)
    };
    var category = new Category { Name = "Fiction", Description = "Novels and stories", IsActive = true };

    db.Books.Add(new Book
    {
        Title = "1984",
        ISBN = "9780451524935",
        Price = 12.99m,
        NumberOfPages = 328,
        YearPublished = 1949,
        InStock = true,
        Author = author,
        Category = category
    });
    db.SaveChanges();
}

var book = db.Books.Include(b => b.Author).Include(b => b.Category).First();
Console.WriteLine($"{book.Title} by {book.Author.FullName} [{book.Category.Name}] - ${book.Price}\n");

PrintSchema(db);

static void PrintSchema(DbContext db)
{
    var conn = db.Database.GetDbConnection();
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
        SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE,
               ISNULL(CAST(CHARACTER_MAXIMUM_LENGTH AS varchar(10)), '-') AS MaxLen,
               IS_NULLABLE
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME <> '__EFMigrationsHistory'
        ORDER BY TABLE_NAME, ORDINAL_POSITION";

    using var r = cmd.ExecuteReader();
    Console.WriteLine($"{"Table",-15}{"Column",-16}{"Type",-10}{"MaxLen",-8}Nullable");
    Console.WriteLine(new string('-', 58));
    while (r.Read())
        Console.WriteLine($"{r.GetString(0),-15}{r.GetString(1),-16}{r.GetString(2),-10}{r.GetString(3),-8}{r.GetString(4)}");
}

