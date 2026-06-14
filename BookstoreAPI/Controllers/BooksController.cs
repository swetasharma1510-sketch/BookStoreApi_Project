using BookstoreAPI.Models.DTOs;
using BookstoreAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAPI.Controllers;

// ── Books ─────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    public BooksController(IBookService bookService) => _bookService = bookService;

    /// <summary>Get paginated list of books with optional filters</summary>
    [HttpGet]
    public async Task<IActionResult> GetBooks([FromQuery] BookQueryParams queryParams)
    {
        var result = await _bookService.GetBooksAsync(queryParams);
        return Ok(new ApiResponse<PagedResult<BookSummaryDto>>(true, null, result));
    }

    /// <summary>Search books by title, ISBN, or author</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new ApiResponse<object>(false, "Search query is required.", null));

        var result = await _bookService.SearchAsync(q);
        return Ok(new ApiResponse<List<BookSummaryDto>>(true, null, result));
    }

    /// <summary>Get a single book by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBook(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        return Ok(new ApiResponse<BookDto>(true, null, book));
    }

    /// <summary>Get books in a category</summary>
    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var books = await _bookService.GetByCategoryAsync(categoryId);
        return Ok(new ApiResponse<List<BookSummaryDto>>(true, null, books));
    }

    /// <summary>[Admin] Create a new book</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateBook([FromBody] CreateBookRequest request)
    {
        var book = await _bookService.CreateAsync(request);
        return CreatedAtAction(nameof(GetBook), new { id = book.Id },
            new ApiResponse<BookDto>(true, "Book created.", book));
    }

    /// <summary>[Admin] Update a book</summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookRequest request)
    {
        var book = await _bookService.UpdateAsync(id, request);
        return Ok(new ApiResponse<BookDto>(true, "Book updated.", book));
    }

    /// <summary>[Admin] Soft-delete a book</summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        await _bookService.DeleteAsync(id);
        return Ok(new ApiResponse<object>(true, "Book deleted.", null));
    }
}

// ── Categories ────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(new ApiResponse<List<CategoryDto>>(true, null, categories));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        return Ok(new ApiResponse<CategoryDto>(true, null, category));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        var category = await _categoryService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = category.Id },
            new ApiResponse<CategoryDto>(true, "Category created.", category));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCategoryRequest request)
    {
        var category = await _categoryService.UpdateAsync(id, request);
        return Ok(new ApiResponse<CategoryDto>(true, "Category updated.", category));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return Ok(new ApiResponse<object>(true, "Category deleted.", null));
    }
}
