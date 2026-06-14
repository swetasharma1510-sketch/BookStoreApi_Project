using BookstoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User>         Users         => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Book>         Books         => Set<Book>();
    public DbSet<Author>       Authors       => Set<Author>();
    public DbSet<BookAuthor>   BookAuthors   => Set<BookAuthor>();
    public DbSet<Category>     Categories    => Set<Category>();
    public DbSet<Order>        Orders        => Set<Order>();
    public DbSet<OrderItem>    OrderItems    => Set<OrderItem>();
    public DbSet<CartItem>     CartItems     => Set<CartItem>();
    public DbSet<Review>       Reviews       => Set<Review>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ── User ──────────────────────────────────────────────────────────────
        mb.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FirstName).HasMaxLength(50);
            e.Property(u => u.LastName).HasMaxLength(50);
            e.Property(u => u.Email).HasMaxLength(256);
            e.Property(u => u.Role).HasMaxLength(20).HasDefaultValue("User");
            e.Property(u => u.PhoneNumber).HasMaxLength(20);
            e.Property(u => u.Address).HasMaxLength(500);
        });

        // ── RefreshToken → User ───────────────────────────────────────────────
        mb.Entity<RefreshToken>(e =>
        {
            e.Property(rt => rt.Token).HasMaxLength(256);
            e.HasOne(rt => rt.User)
             .WithMany(u => u.RefreshTokens)
             .HasForeignKey(rt => rt.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Category ──────────────────────────────────────────────────────────
        mb.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100);
            e.Property(c => c.Slug).HasMaxLength(100);
            e.Property(c => c.Description).HasMaxLength(500);
        });

        // ── Author ────────────────────────────────────────────────────────────
        mb.Entity<Author>(e =>
        {
            e.Property(a => a.FullName).HasMaxLength(200);
            e.Property(a => a.Country).HasMaxLength(100);
        });

        // ── BookAuthor (many-to-many join) ────────────────────────────────────
        mb.Entity<BookAuthor>()
          .HasKey(ba => new { ba.BookId, ba.AuthorId });

        mb.Entity<BookAuthor>()
          .HasOne(ba => ba.Book)
          .WithMany(b => b.BookAuthors)
          .HasForeignKey(ba => ba.BookId)
          .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<BookAuthor>()
          .HasOne(ba => ba.Author)
          .WithMany(a => a.BookAuthors)
          .HasForeignKey(ba => ba.AuthorId)
          .OnDelete(DeleteBehavior.Cascade);

        // ── Book ──────────────────────────────────────────────────────────────
        mb.Entity<Book>(e =>
        {
            e.HasIndex(b => b.ISBN).IsUnique();
            e.Property(b => b.Title).HasMaxLength(200);
            e.Property(b => b.ISBN).HasMaxLength(20);
            e.Property(b => b.Price).HasColumnType("decimal(18,2)");
            e.Property(b => b.Language).HasMaxLength(50).HasDefaultValue("English");
            e.Property(b => b.Publisher).HasMaxLength(200);
            e.Property(b => b.CoverImage).HasMaxLength(500);
            e.HasOne(b => b.Category)
             .WithMany(c => c.Books)
             .HasForeignKey(b => b.CategoryId);
        });

        // ── Order ─────────────────────────────────────────────────────────────
        mb.Entity<Order>(e =>
        {
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.Property(o => o.OrderNumber).HasMaxLength(50);
            e.Property(o => o.SubTotal).HasColumnType("decimal(18,2)");
            e.Property(o => o.TaxAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.ShippingCost).HasColumnType("decimal(18,2)");
            e.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.PaymentMethod).HasMaxLength(50);
            e.Property(o => o.ShippingAddress).HasMaxLength(500);
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(o => o.PaymentStatus).HasConversion<string>().HasMaxLength(20);
        });

        mb.Entity<Order>()
          .HasOne(o => o.User)
          .WithMany(u => u.Orders)
          .HasForeignKey(o => o.UserId)
          .OnDelete(DeleteBehavior.Restrict);

        // ── OrderItem ─────────────────────────────────────────────────────────
        mb.Entity<OrderItem>(e =>
        {
            e.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(oi => oi.SubTotal).HasColumnType("decimal(18,2)");
            e.HasOne(oi => oi.Order)
             .WithMany(o => o.OrderItems)
             .HasForeignKey(oi => oi.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(oi => oi.Book)
             .WithMany(b => b.OrderItems)
             .HasForeignKey(oi => oi.BookId);
        });

        // ── CartItem – unique per user/book ───────────────────────────────────
        mb.Entity<CartItem>(e =>
        {
            e.HasIndex(c => new { c.UserId, c.BookId }).IsUnique();
            e.HasOne(c => c.User)
             .WithMany(u => u.CartItems)
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Book)
             .WithMany(b => b.CartItems)
             .HasForeignKey(c => c.BookId);
        });

        // ── Review – one review per user per book ─────────────────────────────
        mb.Entity<Review>(e =>
        {
            e.HasIndex(r => new { r.UserId, r.BookId }).IsUnique();
            e.Property(r => r.Title).HasMaxLength(200);
            e.HasOne(r => r.User)
             .WithMany(u => u.Reviews)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Book)
             .WithMany(b => b.Reviews)
             .HasForeignKey(r => r.BookId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
