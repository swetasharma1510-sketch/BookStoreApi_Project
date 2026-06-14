using System.ComponentModel.DataAnnotations;

namespace BookstoreAPI.Models.DTOs;

// ── Auth ──────────────────────────────────────────────────────────────────────

public record RegisterRequest(
    [Required, StringLength(50)] string FirstName,
    [Required, StringLength(50)] string LastName,
    [Required, EmailAddress]     string Email,
    [Required, MinLength(8)]     string Password,
    string? PhoneNumber,
    string? Address
);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required]               string Password
);

public record RefreshTokenRequest([Required] string RefreshToken);

public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, MinLength(8)] string NewPassword
);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record UserDto(
    int    Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    string? PhoneNumber,
    string? Address,
    DateTime CreatedAt
);

public record UpdateProfileRequest(
    [StringLength(50)] string? FirstName,
    [StringLength(50)] string? LastName,
    string? PhoneNumber,
    string? Address
);

// ── Books ─────────────────────────────────────────────────────────────────────

public record CreateBookRequest(
    [Required, StringLength(200)] string Title,
    [Required]                    string ISBN,
    string?  Description,
    [Range(0.01, 99999)] decimal  Price,
    [Range(0, int.MaxValue)] int  Stock,
    string?  CoverImage,
    string?  Publisher,
    int?     Pages,
    string?  Language,
    DateTime? PublishedDate,
    [Required] int CategoryId,
    List<int> AuthorIds
);

public record UpdateBookRequest(
    string?  Title,
    string?  Description,
    decimal? Price,
    int?     Stock,
    string?  CoverImage,
    string?  Publisher,
    bool?    IsActive,
    int?     CategoryId
);

public record BookDto(
    int      Id,
    string   Title,
    string   ISBN,
    string?  Description,
    decimal  Price,
    int      Stock,
    string?  CoverImage,
    string?  Publisher,
    int?     Pages,
    string?  Language,
    DateTime? PublishedDate,
    bool     IsActive,
    CategoryDto Category,
    List<AuthorDto> Authors,
    double AverageRating,
    int ReviewCount,
    DateTime CreatedAt
);

public record BookSummaryDto(
    int     Id,
    string  Title,
    decimal Price,
    int     Stock,
    string? CoverImage,
    string  CategoryName,
    double  AverageRating,
    int     ReviewCount
);

// ── Authors & Categories ──────────────────────────────────────────────────────

public record CreateAuthorRequest(
    [Required] string FullName,
    string? Bio,
    string? Country,
    DateTime? BornDate
);

public record AuthorDto(int Id, string FullName, string? Bio, string? Country);

public record CreateCategoryRequest(
    [Required, StringLength(100)] string Name,
    string? Description,
    string? Slug
);

public record CategoryDto(int Id, string Name, string? Description, string? Slug);

// ── Cart ──────────────────────────────────────────────────────────────────────

public record AddToCartRequest(
    [Required] int BookId,
    [Range(1, 100)] int Quantity = 1
);

public record UpdateCartRequest([Range(1, 100)] int Quantity);

public record CartDto(
    List<CartItemDto> Items,
    decimal TotalPrice,
    int TotalItems
);

public record CartItemDto(
    int     Id,
    int     BookId,
    string  BookTitle,
    string? CoverImage,
    decimal UnitPrice,
    int     Quantity,
    decimal SubTotal
);

// ── Orders ────────────────────────────────────────────────────────────────────

public record CreateOrderRequest(
    string?  ShippingAddress,
    string?  PaymentMethod,
    string?  Notes
);

public record UpdateOrderStatusRequest([Required] string Status);

public record OrderDto(
    int           Id,
    string        OrderNumber,
    string        Status,
    string        PaymentStatus,
    string?       PaymentMethod,
    decimal       SubTotal,
    decimal       TaxAmount,
    decimal       ShippingCost,
    decimal       TotalAmount,
    string?       ShippingAddress,
    string?       Notes,
    DateTime      OrderDate,
    DateTime?     DeliveredAt,
    List<OrderItemDto> Items,
    UserDto       User
);

public record OrderItemDto(
    int     Id,
    int     BookId,
    string  BookTitle,
    string? CoverImage,
    int     Quantity,
    decimal UnitPrice,
    decimal SubTotal
);

// ── Reviews ───────────────────────────────────────────────────────────────────

public record CreateReviewRequest(
    [Required] int BookId,
    [Range(1, 5)] int Rating,
    string? Title,
    string? Comment
);

public record ReviewDto(
    int      Id,
    int      Rating,
    string?  Title,
    string?  Comment,
    bool     IsApproved,
    DateTime CreatedAt,
    string   UserName,
    int      BookId,
    string   BookTitle
);

// ── Shared ────────────────────────────────────────────────────────────────────

public record PagedResult<T>(
    List<T> Items,
    int     TotalCount,
    int     Page,
    int     PageSize,
    int     TotalPages
);

public record ApiResponse<T>(bool Success, string? Message, T? Data);

public record BookQueryParams(
    string?  Search     = null,
    int?     CategoryId = null,
    decimal? MinPrice   = null,
    decimal? MaxPrice   = null,
    string   SortBy     = "title",
    string   SortOrder  = "asc",
    int      Page       = 1,
    int      PageSize   = 12
);
