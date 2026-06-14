using BookstoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // ── Roles / Admin User ────────────────────────────────────────────────
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    FirstName    = "Admin",
                    LastName     = "User",
                    Email        = "admin@bookstore.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role         = "Admin"
                },
                new User
                {
                    FirstName    = "John",
                    LastName     = "Doe",
                    Email        = "john@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role         = "User"
                }
            );
            await db.SaveChangesAsync();
        }

        // ── Categories ────────────────────────────────────────────────────────
        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Fiction",        Slug = "fiction",          Description = "Novels, stories, and imaginative narratives" },
                new Category { Name = "Non-Fiction",    Slug = "non-fiction",      Description = "Based on real events and facts" },
                new Category { Name = "Science",        Slug = "science",          Description = "Scientific books and research" },
                new Category { Name = "Technology",     Slug = "technology",       Description = "Programming, software, and tech guides" },
                new Category { Name = "Self-Help",      Slug = "self-help",        Description = "Personal development and growth" },
                new Category { Name = "History",        Slug = "history",          Description = "Historical accounts and biographies" },
                new Category { Name = "Children",       Slug = "children",         Description = "Books for kids and young readers" },
                new Category { Name = "Business",       Slug = "business",         Description = "Business, economics, and finance" }
            );
            await db.SaveChangesAsync();
        }

        // ── Authors ───────────────────────────────────────────────────────────
        if (!await db.Authors.AnyAsync())
        {
            db.Authors.AddRange(
                new Author { FullName = "George Orwell",       Country = "UK",  Bio = "English novelist and essayist, journalist and critic." },
                new Author { FullName = "J.K. Rowling",        Country = "UK",  Bio = "Author of the Harry Potter fantasy series." },
                new Author { FullName = "Robert C. Martin",    Country = "USA", Bio = "Software engineer and author known as 'Uncle Bob'." },
                new Author { FullName = "Yuval Noah Harari",   Country = "Israel", Bio = "Israeli public intellectual and professor of history." },
                new Author { FullName = "Stephen Hawking",     Country = "UK",  Bio = "Theoretical physicist, cosmologist, and author." },
                new Author { FullName = "Dale Carnegie",       Country = "USA", Bio = "American writer and lecturer on self-improvement." },
                new Author { FullName = "Harper Lee",          Country = "USA", Bio = "Author of To Kill a Mockingbird." },
                new Author { FullName = "Martin Fowler",       Country = "UK",  Bio = "Author and speaker on software development." }
            );
            await db.SaveChangesAsync();
        }

        // ── Books ─────────────────────────────────────────────────────────────
        if (!await db.Books.AnyAsync())
        {
            var catFiction  = await db.Categories.FirstAsync(c => c.Slug == "fiction");
            var catTech     = await db.Categories.FirstAsync(c => c.Slug == "technology");
            var catNonFic   = await db.Categories.FirstAsync(c => c.Slug == "non-fiction");
            var catSci      = await db.Categories.FirstAsync(c => c.Slug == "science");
            var catSelf     = await db.Categories.FirstAsync(c => c.Slug == "self-help");

            var orwell      = await db.Authors.FirstAsync(a => a.FullName == "George Orwell");
            var rowling     = await db.Authors.FirstAsync(a => a.FullName == "J.K. Rowling");
            var martin      = await db.Authors.FirstAsync(a => a.FullName == "Robert C. Martin");
            var harari      = await db.Authors.FirstAsync(a => a.FullName == "Yuval Noah Harari");
            var hawking     = await db.Authors.FirstAsync(a => a.FullName == "Stephen Hawking");
            var carnegie    = await db.Authors.FirstAsync(a => a.FullName == "Dale Carnegie");
            var harper      = await db.Authors.FirstAsync(a => a.FullName == "Harper Lee");
            var fowler      = await db.Authors.FirstAsync(a => a.FullName == "Martin Fowler");

            var books = new List<Book>
            {
                new Book { Title = "1984",                    ISBN = "978-0451524935", Price = 12.99m, Stock = 50, CategoryId = catFiction.Id,  Publisher = "Secker & Warburg",  Pages = 328,  PublishedDate = new DateTime(1949,6,8),  Description = "A dystopian social science fiction novel about totalitarianism." },
                new Book { Title = "Animal Farm",             ISBN = "978-0451526342", Price = 9.99m,  Stock = 35, CategoryId = catFiction.Id,  Publisher = "Secker & Warburg",  Pages = 112,  PublishedDate = new DateTime(1945,8,17), Description = "A satirical allegorical novella about farm animals." },
                new Book { Title = "Harry Potter and the Philosopher's Stone", ISBN = "978-0439708180", Price = 14.99m, Stock = 80, CategoryId = catFiction.Id, Publisher = "Bloomsbury", Pages = 309, PublishedDate = new DateTime(1997,6,26), Description = "The first novel in the Harry Potter fantasy series." },
                new Book { Title = "Clean Code",              ISBN = "978-0132350884", Price = 39.99m, Stock = 40, CategoryId = catTech.Id,    Publisher = "Prentice Hall",     Pages = 431,  PublishedDate = new DateTime(2008,8,1),  Description = "A handbook of agile software craftsmanship." },
                new Book { Title = "Refactoring",             ISBN = "978-0201485677", Price = 44.99m, Stock = 25, CategoryId = catTech.Id,    Publisher = "Addison-Wesley",    Pages = 448,  PublishedDate = new DateTime(1999,7,8),  Description = "Improving the design of existing code." },
                new Book { Title = "Sapiens",                 ISBN = "978-0062316097", Price = 18.99m, Stock = 60, CategoryId = catNonFic.Id,  Publisher = "Harper",            Pages = 443,  PublishedDate = new DateTime(2011,1,1),  Description = "A brief history of humankind." },
                new Book { Title = "A Brief History of Time", ISBN = "978-0553380163", Price = 16.99m, Stock = 30, CategoryId = catSci.Id,     Publisher = "Bantam Dell",       Pages = 212,  PublishedDate = new DateTime(1988,4,1),  Description = "An accessible overview of modern physics." },
                new Book { Title = "How to Win Friends and Influence People", ISBN = "978-0671027032", Price = 13.99m, Stock = 55, CategoryId = catSelf.Id, Publisher = "Simon & Schuster", Pages = 291, PublishedDate = new DateTime(1936,10,1), Description = "Classic guide to interpersonal skills." },
                new Book { Title = "To Kill a Mockingbird",   ISBN = "978-0061935466", Price = 11.99m, Stock = 45, CategoryId = catFiction.Id, Publisher = "J. B. Lippincott & Co.", Pages = 281, PublishedDate = new DateTime(1960,7,11), Description = "A novel about racial injustice and moral growth in the South." },
                new Book { Title = "Homo Deus",               ISBN = "978-0062464316", Price = 17.99m, Stock = 28, CategoryId = catNonFic.Id,  Publisher = "Harper",            Pages = 450,  PublishedDate = new DateTime(2015,9,4),  Description = "A brief history of tomorrow." }
            };

            db.Books.AddRange(books);
            await db.SaveChangesAsync();

            // Book-Author relationships
            var b1984    = await db.Books.FirstAsync(b => b.ISBN == "978-0451524935");
            var bAnimal  = await db.Books.FirstAsync(b => b.ISBN == "978-0451526342");
            var bHarry   = await db.Books.FirstAsync(b => b.ISBN == "978-0439708180");
            var bClean   = await db.Books.FirstAsync(b => b.ISBN == "978-0132350884");
            var bRefact  = await db.Books.FirstAsync(b => b.ISBN == "978-0201485677");
            var bSap     = await db.Books.FirstAsync(b => b.ISBN == "978-0062316097");
            var bHist    = await db.Books.FirstAsync(b => b.ISBN == "978-0553380163");
            var bHow     = await db.Books.FirstAsync(b => b.ISBN == "978-0671027032");
            var bMock    = await db.Books.FirstAsync(b => b.ISBN == "978-0061935466");
            var bHomo    = await db.Books.FirstAsync(b => b.ISBN == "978-0062464316");

            db.BookAuthors.AddRange(
                new BookAuthor { BookId = b1984.Id,   AuthorId = orwell.Id   },
                new BookAuthor { BookId = bAnimal.Id, AuthorId = orwell.Id   },
                new BookAuthor { BookId = bHarry.Id,  AuthorId = rowling.Id  },
                new BookAuthor { BookId = bClean.Id,  AuthorId = martin.Id   },
                new BookAuthor { BookId = bRefact.Id, AuthorId = fowler.Id   },
                new BookAuthor { BookId = bSap.Id,    AuthorId = harari.Id   },
                new BookAuthor { BookId = bHist.Id,   AuthorId = hawking.Id  },
                new BookAuthor { BookId = bHow.Id,    AuthorId = carnegie.Id },
                new BookAuthor { BookId = bMock.Id,   AuthorId = harper.Id   },
                new BookAuthor { BookId = bHomo.Id,   AuthorId = harari.Id   }
            );
            await db.SaveChangesAsync();
        }
    }
}
