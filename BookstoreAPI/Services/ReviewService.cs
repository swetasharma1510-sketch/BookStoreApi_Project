using BookstoreAPI.Data;
using BookstoreAPI.Models;
using BookstoreAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Services;

public interface IReviewService
{
    Task<List<ReviewDto>> GetBookReviewsAsync(int bookId);
    Task<ReviewDto>       CreateReviewAsync(int userId, CreateReviewRequest req);
    Task<ReviewDto>       ApproveReviewAsync(int reviewId);
    Task                  DeleteReviewAsync(int reviewId, int userId, bool isAdmin);
    Task<List<ReviewDto>> GetPendingReviewsAsync();
}

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;
    public ReviewService(AppDbContext db) => _db = db;

    public async Task<List<ReviewDto>> GetBookReviewsAsync(int bookId) =>
        await _db.Reviews
            .Include(r => r.User)
            .Include(r => r.Book)
            .Where(r => r.BookId == bookId && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => MapDto(r))
            .ToListAsync();

    public async Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewRequest req)
    {
        if (!await _db.Books.AnyAsync(b => b.Id == req.BookId))
            throw new KeyNotFoundException("Book not found.");

        var hasPurchased = await _db.Orders
            .Include(o => o.OrderItems)
            .AnyAsync(o => o.UserId == userId &&
                           o.Status == OrderStatus.Delivered &&
                           o.OrderItems.Any(oi => oi.BookId == req.BookId));

        // Allow review only if purchased (or remove this check for open reviews)
        // Uncomment to enforce:
        // if (!hasPurchased) throw new InvalidOperationException("You must purchase this book to review it.");

        if (await _db.Reviews.AnyAsync(r => r.UserId == userId && r.BookId == req.BookId))
            throw new InvalidOperationException("You have already reviewed this book.");

        var review = new Review
        {
            UserId  = userId,
            BookId  = req.BookId,
            Rating  = req.Rating,
            Title   = req.Title,
            Comment = req.Comment
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        await _db.Entry(review).Reference(r => r.User).LoadAsync();
        await _db.Entry(review).Reference(r => r.Book).LoadAsync();

        return MapDto(review);
    }

    public async Task<ReviewDto> ApproveReviewAsync(int reviewId)
    {
        var review = await _db.Reviews
            .Include(r => r.User)
            .Include(r => r.Book)
            .FirstOrDefaultAsync(r => r.Id == reviewId)
            ?? throw new KeyNotFoundException("Review not found.");

        review.IsApproved = true;
        await _db.SaveChangesAsync();
        return MapDto(review);
    }

    public async Task DeleteReviewAsync(int reviewId, int userId, bool isAdmin)
    {
        var review = await _db.Reviews.FindAsync(reviewId)
            ?? throw new KeyNotFoundException("Review not found.");

        if (!isAdmin && review.UserId != userId)
            throw new UnauthorizedAccessException("Cannot delete this review.");

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
    }

    public async Task<List<ReviewDto>> GetPendingReviewsAsync() =>
        await _db.Reviews
            .Include(r => r.User)
            .Include(r => r.Book)
            .Where(r => !r.IsApproved)
            .OrderBy(r => r.CreatedAt)
            .Select(r => MapDto(r))
            .ToListAsync();

    private static ReviewDto MapDto(Review r) => new(
        r.Id, r.Rating, r.Title, r.Comment, r.IsApproved, r.CreatedAt,
        $"{r.User.FirstName} {r.User.LastName}",
        r.BookId, r.Book.Title);
}
