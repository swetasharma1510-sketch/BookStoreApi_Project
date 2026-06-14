using BookstoreAPI.Data;
using BookstoreAPI.Models;
using BookstoreAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Services;

// ── IBookService ──────────────────────────────────────────────────────────────

public interface IBookService
{
    Task<PagedResult<BookSummaryDto>> GetBooksAsync(BookQueryParams p);
    Task<BookDto>    GetByIdAsync(int id);
    Task<BookDto>    CreateAsync(CreateBookRequest req);
    Task<BookDto>    UpdateAsync(int id, UpdateBookRequest req);
    Task             DeleteAsync(int id);
    Task<List<BookSummaryDto>> GetByCategoryAsync(int categoryId);
    Task<List<BookSummaryDto>> SearchAsync(string query);
}

public class BookService : IBookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<PagedResult<BookSummaryDto>> GetBooksAsync(BookQueryParams p)
    {
        var query = _db.Books
            .Include(b => b.Category)
            .Include(b => b.Reviews)
            .Where(b => b.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(p.Search))
            query = query.Where(b => b.Title.Contains(p.Search) || b.ISBN.Contains(p.Search));

        if (p.CategoryId.HasValue)
            query = query.Where(b => b.CategoryId == p.CategoryId.Value);

        if (p.MinPrice.HasValue)
            query = query.Where(b => b.Price >= p.MinPrice.Value);

        if (p.MaxPrice.HasValue)
            query = query.Where(b => b.Price <= p.MaxPrice.Value);

        query = (p.SortBy?.ToLower(), p.SortOrder?.ToLower()) switch
        {
            ("price",   "desc") => query.OrderByDescending(b => b.Price),
            ("price",   _     ) => query.OrderBy(b => b.Price),
            ("newest",  _     ) => query.OrderByDescending(b => b.CreatedAt),
            _                   => query.OrderBy(b => b.Title)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((p.Page - 1) * p.PageSize)
            .Take(p.PageSize)
            .Select(b => new BookSummaryDto(
                b.Id, b.Title, b.Price, b.Stock, b.CoverImage,
                b.Category.Name,
                b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0,
                b.Reviews.Count))
            .ToListAsync();

        return new PagedResult<BookSummaryDto>(
            items, totalCount, p.Page, p.PageSize,
            (int)Math.Ceiling(totalCount / (double)p.PageSize));
    }

    public async Task<BookDto> GetByIdAsync(int id)
    {
        var book = await _db.Books
            .Include(b => b.Category)
            .Include(b => b.Reviews)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new KeyNotFoundException("Book not found.");

        return MapBookDto(book);
    }

    public async Task<BookDto> CreateAsync(CreateBookRequest req)
    {
        if (await _db.Books.AnyAsync(b => b.ISBN == req.ISBN))
            throw new InvalidOperationException("ISBN already exists.");

        var book = new Book
        {
            Title         = req.Title,
            ISBN          = req.ISBN,
            Description   = req.Description,
            Price         = req.Price,
            Stock         = req.Stock,
            CoverImage    = req.CoverImage,
            Publisher     = req.Publisher,
            Pages         = req.Pages,
            Language      = req.Language ?? "English",
            PublishedDate = req.PublishedDate,
            CategoryId    = req.CategoryId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        foreach (var authorId in req.AuthorIds ?? new List<int>())
            _db.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });

        await _db.SaveChangesAsync();
        return await GetByIdAsync(book.Id);
    }

    public async Task<BookDto> UpdateAsync(int id, UpdateBookRequest req)
    {
        var book = await _db.Books.FindAsync(id)
            ?? throw new KeyNotFoundException("Book not found.");

        if (req.Title       is not null) book.Title      = req.Title;
        if (req.Description is not null) book.Description = req.Description;
        if (req.Price       is not null) book.Price      = req.Price.Value;
        if (req.Stock       is not null) book.Stock      = req.Stock.Value;
        if (req.CoverImage  is not null) book.CoverImage = req.CoverImage;
        if (req.Publisher   is not null) book.Publisher  = req.Publisher;
        if (req.IsActive    is not null) book.IsActive   = req.IsActive.Value;
        if (req.CategoryId  is not null) book.CategoryId = req.CategoryId.Value;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _db.Books.FindAsync(id)
            ?? throw new KeyNotFoundException("Book not found.");
        book.IsActive = false;
        await _db.SaveChangesAsync();
    }

    public async Task<List<BookSummaryDto>> GetByCategoryAsync(int categoryId) =>
        await _db.Books
            .Include(b => b.Category)
            .Include(b => b.Reviews)
            .Where(b => b.CategoryId == categoryId && b.IsActive)
            .Select(b => new BookSummaryDto(
                b.Id, b.Title, b.Price, b.Stock, b.CoverImage,
                b.Category.Name,
                b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0,
                b.Reviews.Count))
            .ToListAsync();

    public async Task<List<BookSummaryDto>> SearchAsync(string query) =>
        await _db.Books
            .Include(b => b.Category)
            .Include(b => b.Reviews)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Where(b => b.IsActive && (
                b.Title.Contains(query) ||
                b.ISBN.Contains(query) ||
                b.BookAuthors.Any(ba => ba.Author.FullName.Contains(query))))
            .Select(b => new BookSummaryDto(
                b.Id, b.Title, b.Price, b.Stock, b.CoverImage,
                b.Category.Name,
                b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0,
                b.Reviews.Count))
            .ToListAsync();

    private static BookDto MapBookDto(Book b) => new(
        b.Id, b.Title, b.ISBN, b.Description, b.Price, b.Stock,
        b.CoverImage, b.Publisher, b.Pages, b.Language, b.PublishedDate,
        b.IsActive,
        new CategoryDto(b.Category.Id, b.Category.Name, b.Category.Description, b.Category.Slug),
        b.BookAuthors.Select(ba => new AuthorDto(
            ba.Author.Id, ba.Author.FullName, ba.Author.Bio, ba.Author.Country)).ToList(),
        b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0,
        b.Reviews.Count,
        b.CreatedAt);
}

// ── ICategoryService ──────────────────────────────────────────────────────────

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto>       GetByIdAsync(int id);
    Task<CategoryDto>       CreateAsync(CreateCategoryRequest req);
    Task<CategoryDto>       UpdateAsync(int id, CreateCategoryRequest req);
    Task                    DeleteAsync(int id);
}

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    public CategoryService(AppDbContext db) => _db = db;

    public async Task<List<CategoryDto>> GetAllAsync() =>
        await _db.Categories
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.Slug))
            .ToListAsync();

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var c = await _db.Categories.FindAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");
        return new CategoryDto(c.Id, c.Name, c.Description, c.Slug);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest req)
    {
        var category = new Category { Name = req.Name, Description = req.Description, Slug = req.Slug };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return new CategoryDto(category.Id, category.Name, category.Description, category.Slug);
    }

    public async Task<CategoryDto> UpdateAsync(int id, CreateCategoryRequest req)
    {
        var c = await _db.Categories.FindAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");
        c.Name = req.Name; c.Description = req.Description; c.Slug = req.Slug;
        await _db.SaveChangesAsync();
        return new CategoryDto(c.Id, c.Name, c.Description, c.Slug);
    }

    public async Task DeleteAsync(int id)
    {
        var c = await _db.Categories.FindAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");
        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();
    }
}
