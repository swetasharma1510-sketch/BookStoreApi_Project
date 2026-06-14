namespace BookstoreAPI.Models;

// ── User & Auth ───────────────────────────────────────────────────────────────

public class User
{
    public int    Id           { get; set; }
    public string FirstName    { get; set; } = string.Empty;
    public string LastName     { get; set; } = string.Empty;
    public string Email        { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role         { get; set; } = "User";  // "User" | "Admin"
    public string? PhoneNumber { get; set; }
    public string? Address     { get; set; }
    public bool   IsActive     { get; set; } = true;
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<Order>        Orders        { get; set; } = new List<Order>();
    public ICollection<CartItem>     CartItems     { get; set; } = new List<CartItem>();
    public ICollection<Review>       Reviews       { get; set; } = new List<Review>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public class RefreshToken
{
    public int      Id        { get; set; }
    public string   Token     { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool     IsRevoked { get; set; } = false;

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;
}

// ── Catalog ───────────────────────────────────────────────────────────────────

public class Category
{
    public int    Id          { get; set; }
    public string Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Slug       { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Author
{
    public int     Id        { get; set; }
    public string  FullName  { get; set; } = string.Empty;
    public string? Bio       { get; set; }
    public string? Country   { get; set; }
    public DateTime? BornDate { get; set; }

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}

public class Book
{
    public int     Id          { get; set; }
    public string  Title       { get; set; } = string.Empty;
    public string  ISBN        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price       { get; set; }
    public int     Stock       { get; set; }
    public string? CoverImage  { get; set; }
    public string? Publisher   { get; set; }
    public int?    Pages       { get; set; }
    public string? Language    { get; set; } = "English";
    public DateTime? PublishedDate { get; set; }
    public bool    IsActive    { get; set; } = true;
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;

    public int      CategoryId { get; set; }
    public Category Category   { get; set; } = null!;

    // Navigation
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<OrderItem>  OrderItems  { get; set; } = new List<OrderItem>();
    public ICollection<CartItem>   CartItems   { get; set; } = new List<CartItem>();
    public ICollection<Review>     Reviews     { get; set; } = new List<Review>();
}

public class BookAuthor
{
    public int    BookId   { get; set; }
    public Book   Book     { get; set; } = null!;
    public int    AuthorId { get; set; }
    public Author Author   { get; set; } = null!;
}

// ── Orders ────────────────────────────────────────────────────────────────────

public enum OrderStatus { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled, Refunded }
public enum PaymentStatus { Unpaid, Paid, Failed, Refunded }

public class Order
{
    public int           Id             { get; set; }
    public string        OrderNumber    { get; set; } = string.Empty;
    public OrderStatus   Status         { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus  { get; set; } = PaymentStatus.Unpaid;
    public string?       PaymentMethod  { get; set; }
    public decimal       SubTotal       { get; set; }
    public decimal       TaxAmount      { get; set; }
    public decimal       ShippingCost   { get; set; }
    public decimal       TotalAmount    { get; set; }
    public string?       ShippingAddress { get; set; }
    public string?       Notes          { get; set; }
    public DateTime      OrderDate      { get; set; } = DateTime.UtcNow;
    public DateTime?     DeliveredAt    { get; set; }

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int     Id        { get; set; }
    public int     Quantity  { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal  { get; set; }

    public int   OrderId { get; set; }
    public Order Order   { get; set; } = null!;
    public int   BookId  { get; set; }
    public Book  Book    { get; set; } = null!;
}

// ── Cart ──────────────────────────────────────────────────────────────────────

public class CartItem
{
    public int      Id        { get; set; }
    public int      Quantity  { get; set; }
    public DateTime AddedAt   { get; set; } = DateTime.UtcNow;

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;
    public int  BookId { get; set; }
    public Book Book   { get; set; } = null!;
}

// ── Reviews ───────────────────────────────────────────────────────────────────

public class Review
{
    public int    Id         { get; set; }
    public int    Rating     { get; set; }   // 1–5
    public string? Title     { get; set; }
    public string? Comment   { get; set; }
    public bool   IsApproved { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;
    public int  BookId { get; set; }
    public Book Book   { get; set; } = null!;
}
