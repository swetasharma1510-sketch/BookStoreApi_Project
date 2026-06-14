using BookstoreAPI.Models.DTOs;
using BookstoreAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookstoreAPI.Controllers;

// ── Cart ──────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    public CartController(ICartService cartService) => _cartService = cartService;

    /// <summary>Get current user's cart</summary>
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var cart = await _cartService.GetCartAsync(GetUserId());
        return Ok(new ApiResponse<CartDto>(true, null, cart));
    }

    /// <summary>Add an item to cart</summary>
    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        var cart = await _cartService.AddToCartAsync(GetUserId(), request);
        return Ok(new ApiResponse<CartDto>(true, "Item added to cart.", cart));
    }

    /// <summary>Update quantity of a cart item</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateCartRequest request)
    {
        var cart = await _cartService.UpdateQuantityAsync(GetUserId(), id, request);
        return Ok(new ApiResponse<CartDto>(true, "Quantity updated.", cart));
    }

    /// <summary>Remove an item from cart</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var cart = await _cartService.RemoveFromCartAsync(GetUserId(), id);
        return Ok(new ApiResponse<CartDto>(true, "Item removed.", cart));
    }

    /// <summary>Clear entire cart</summary>
    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        await _cartService.ClearCartAsync(GetUserId());
        return Ok(new ApiResponse<object>(true, "Cart cleared.", null));
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}

// ── Orders ────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService) => _orderService = orderService;

    /// <summary>Place a new order from cart</summary>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderRequest request)
    {
        var order = await _orderService.PlaceOrderAsync(GetUserId(), request);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id },
            new ApiResponse<OrderDto>(true, "Order placed successfully.", order));
    }

    /// <summary>Get current user's orders</summary>
    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var orders = await _orderService.GetUserOrdersAsync(GetUserId(), page, pageSize);
        return Ok(new ApiResponse<PagedResult<OrderDto>>(true, null, orders));
    }

    /// <summary>[Admin] Get all orders</summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetAllOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var orders = await _orderService.GetAllOrdersAsync(page, pageSize);
        return Ok(new ApiResponse<PagedResult<OrderDto>>(true, null, orders));
    }

    /// <summary>Get order by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var isAdmin = User.IsInRole("Admin");
        var order   = await _orderService.GetByIdAsync(id, GetUserId(), isAdmin);
        return Ok(new ApiResponse<OrderDto>(true, null, order));
    }

    /// <summary>[Admin] Update order status</summary>
    [HttpPut("{id}/status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = await _orderService.UpdateStatusAsync(id, request);
        return Ok(new ApiResponse<OrderDto>(true, "Status updated.", order));
    }

    /// <summary>Cancel an order</summary>
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var isAdmin = User.IsInRole("Admin");
        await _orderService.CancelOrderAsync(id, GetUserId(), isAdmin);
        return Ok(new ApiResponse<object>(true, "Order cancelled.", null));
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
