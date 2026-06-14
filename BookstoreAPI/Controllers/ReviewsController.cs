using BookstoreAPI.Models.DTOs;
using BookstoreAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookstoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;
    public ReviewsController(IReviewService reviewService) => _reviewService = reviewService;

    /// <summary>Get approved reviews for a book</summary>
    [HttpGet("book/{bookId}")]
    public async Task<IActionResult> GetBookReviews(int bookId)
    {
        var reviews = await _reviewService.GetBookReviewsAsync(bookId);
        return Ok(new ApiResponse<List<ReviewDto>>(true, null, reviews));
    }

    /// <summary>Submit a review for a book (must be logged in)</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request)
    {
        var review = await _reviewService.CreateReviewAsync(GetUserId(), request);
        return CreatedAtAction(nameof(GetBookReviews), new { bookId = request.BookId },
            new ApiResponse<ReviewDto>(true, "Review submitted for approval.", review));
    }

    /// <summary>[Admin] Get all pending reviews</summary>
    [HttpGet("pending")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetPending()
    {
        var reviews = await _reviewService.GetPendingReviewsAsync();
        return Ok(new ApiResponse<List<ReviewDto>>(true, null, reviews));
    }

    /// <summary>[Admin] Approve a review</summary>
    [HttpPut("{id}/approve")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ApproveReview(int id)
    {
        var review = await _reviewService.ApproveReviewAsync(id);
        return Ok(new ApiResponse<ReviewDto>(true, "Review approved.", review));
    }

    /// <summary>Delete a review (own or admin)</summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var isAdmin = User.IsInRole("Admin");
        await _reviewService.DeleteReviewAsync(id, GetUserId(), isAdmin);
        return Ok(new ApiResponse<object>(true, "Review deleted.", null));
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
