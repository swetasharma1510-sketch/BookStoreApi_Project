using BookstoreAPI.Data;
using BookstoreAPI.Models;
using BookstoreAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAPI.Services;

// ── ICartService ──────────────────────────────────────────────────────────────

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task<CartDto> AddToCartAsync(int userId, AddToCartRequest req);
    Task<CartDto> UpdateQuantityAsync(int userId, int cartItemId, UpdateCartRequest req);
    Task<CartDto> RemoveFromCartAsync(int userId, int cartItemId);
    Task          ClearCartAsync(int userId);
}

public class CartService : ICartService
{
    private readonly AppDbContext _db;
    public CartService(AppDbContext db) => _db = db;

    public async Task<CartDto> GetCartAsync(int userId) =>
        await BuildCartDtoAsync(userId);

    public async Task<CartDto> AddToCartAsync(int userId, AddToCartRequest req)
    {
        var book = await _db.Books.FindAsync(req.BookId)
            ?? throw new KeyNotFoundException("Book not found.");

        if (book.Stock < req.Quantity)
            throw new InvalidOperationException($"Only {book.Stock} copies in stock.");

        var existing = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == req.BookId);

        if (existing is not null)
        {
            existing.Quantity += req.Quantity;
            if (existing.Quantity > book.Stock)
                throw new InvalidOperationException($"Cannot add more than {book.Stock} copies.");
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                UserId   = userId,
                BookId   = req.BookId,
                Quantity = req.Quantity
            });
        }

        await _db.SaveChangesAsync();
        return await BuildCartDtoAsync(userId);
    }

    public async Task<CartDto> UpdateQuantityAsync(int userId, int cartItemId, UpdateCartRequest req)
    {
        var item = await _db.CartItems
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        if (item.Book.Stock < req.Quantity)
            throw new InvalidOperationException($"Only {item.Book.Stock} copies in stock.");

        item.Quantity = req.Quantity;
        await _db.SaveChangesAsync();
        return await BuildCartDtoAsync(userId);
    }

    public async Task<CartDto> RemoveFromCartAsync(int userId, int cartItemId)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return await BuildCartDtoAsync(userId);
    }

    public async Task ClearCartAsync(int userId)
    {
        var items = await _db.CartItems.Where(c => c.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
    }

    private async Task<CartDto> BuildCartDtoAsync(int userId)
    {
        var items = await _db.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var dtoItems = items.Select(c => new CartItemDto(
            c.Id, c.BookId, c.Book.Title, c.Book.CoverImage,
            c.Book.Price, c.Quantity, c.Book.Price * c.Quantity)).ToList();

        return new CartDto(dtoItems, dtoItems.Sum(i => i.SubTotal), dtoItems.Sum(i => i.Quantity));
    }
}

// ── IOrderService ─────────────────────────────────────────────────────────────

public interface IOrderService
{
    Task<OrderDto>            PlaceOrderAsync(int userId, CreateOrderRequest req);
    Task<PagedResult<OrderDto>> GetUserOrdersAsync(int userId, int page, int pageSize);
    Task<PagedResult<OrderDto>> GetAllOrdersAsync(int page, int pageSize);
    Task<OrderDto>            GetByIdAsync(int orderId, int userId, bool isAdmin);
    Task<OrderDto>            UpdateStatusAsync(int orderId, UpdateOrderStatusRequest req);
    Task                      CancelOrderAsync(int orderId, int userId, bool isAdmin);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderDto> PlaceOrderAsync(int userId, CreateOrderRequest req)
    {
        var cartItems = await _db.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
            throw new InvalidOperationException("Cart is empty.");

        // Validate stock
        foreach (var item in cartItems)
        {
            if (item.Book.Stock < item.Quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock for \"{item.Book.Title}\". Available: {item.Book.Stock}.");
        }

        var subTotal     = cartItems.Sum(c => c.Book.Price * c.Quantity);
        var taxAmount    = Math.Round(subTotal * 0.08m, 2);   // 8% tax
        var shippingCost = subTotal >= 50 ? 0m : 4.99m;       // Free shipping over $50
        var total        = subTotal + taxAmount + shippingCost;

        var order = new Order
        {
            OrderNumber     = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            UserId          = userId,
            SubTotal        = subTotal,
            TaxAmount       = taxAmount,
            ShippingCost    = shippingCost,
            TotalAmount     = total,
            ShippingAddress = req.ShippingAddress,
            PaymentMethod   = req.PaymentMethod,
            Notes           = req.Notes,
            Status          = OrderStatus.Pending,
            PaymentStatus   = PaymentStatus.Unpaid
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Create order items & deduct stock
        foreach (var item in cartItems)
        {
            _db.OrderItems.Add(new OrderItem
            {
                OrderId   = order.Id,
                BookId    = item.BookId,
                Quantity  = item.Quantity,
                UnitPrice = item.Book.Price,
                SubTotal  = item.Book.Price * item.Quantity
            });
            item.Book.Stock -= item.Quantity;
        }

        // Clear cart
        _db.CartItems.RemoveRange(cartItems);
        await _db.SaveChangesAsync();

        return await GetOrderDtoAsync(order.Id);
    }

    public async Task<PagedResult<OrderDto>> GetUserOrdersAsync(int userId, int page, int pageSize)
    {
        var total = await _db.Orders.CountAsync(o => o.UserId == userId);
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => o.Id)
            .ToListAsync();

        var dtos = new List<OrderDto>();
        foreach (var id in orders)
            dtos.Add(await GetOrderDtoAsync(id));

        return new PagedResult<OrderDto>(dtos, total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResult<OrderDto>> GetAllOrdersAsync(int page, int pageSize)
    {
        var total = await _db.Orders.CountAsync();
        var orders = await _db.Orders
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => o.Id)
            .ToListAsync();

        var dtos = new List<OrderDto>();
        foreach (var id in orders)
            dtos.Add(await GetOrderDtoAsync(id));

        return new PagedResult<OrderDto>(dtos, total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<OrderDto> GetByIdAsync(int orderId, int userId, bool isAdmin)
    {
        var order = await _db.Orders.FindAsync(orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!isAdmin && order.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        return await GetOrderDtoAsync(orderId);
    }

    public async Task<OrderDto> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest req)
    {
        var order = await _db.Orders.FindAsync(orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var status))
            throw new ArgumentException($"Invalid status: {req.Status}");

        order.Status = status;
        if (status == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return await GetOrderDtoAsync(orderId);
    }

    public async Task CancelOrderAsync(int orderId, int userId, bool isAdmin)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!isAdmin && order.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        if (order.Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot cancel this order.");

        order.Status = OrderStatus.Cancelled;

        // Restock
        foreach (var item in order.OrderItems)
            item.Book.Stock += item.Quantity;

        await _db.SaveChangesAsync();
    }

    private async Task<OrderDto> GetOrderDtoAsync(int orderId)
    {
        var o = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        var user = new UserDto(
            o.User.Id, o.User.FirstName, o.User.LastName, o.User.Email,
            o.User.Role, o.User.PhoneNumber, o.User.Address, o.User.CreatedAt);

        var items = o.OrderItems.Select(oi => new OrderItemDto(
            oi.Id, oi.BookId, oi.Book.Title, oi.Book.CoverImage,
            oi.Quantity, oi.UnitPrice, oi.SubTotal)).ToList();

        return new OrderDto(
            o.Id, o.OrderNumber, o.Status.ToString(), o.PaymentStatus.ToString(),
            o.PaymentMethod, o.SubTotal, o.TaxAmount, o.ShippingCost, o.TotalAmount,
            o.ShippingAddress, o.Notes, o.OrderDate, o.DeliveredAt, items, user);
    }
}
