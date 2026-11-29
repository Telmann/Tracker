using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Tracker.Data;
using Tracker.Models;

namespace Tracker.Controllers;

[Authorize]
[ApiController]
[Route("books")]
public class BookController : ControllerBase
{
    private static BookResponse ToResponse(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Status = book.Status,
        };
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("User doesnt have ID");

    private IQueryable<Book> MyBooks()
    {
        var ownerId = CurrentUserId;
        return _db.Books.Where(book => book.OwnerId == ownerId);
    }

    private readonly BooksDbContext _db;
    public BookController(BooksDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll([FromQuery] BookStatus? status)
    {
        var query = MyBooks();

        if (status.HasValue)
        {
            query = query
            .Where(book => book.Status == status.Value);
        }

        var books = await query
            .OrderBy(book => book.Id)
            .Select(book => new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Status = book.Status,
            })
            .ToListAsync();

        return books;

    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int id)
    {
        var book = await MyBooks().SingleOrDefaultAsync(book => book.Id == id);
        
        if (book is null)
        {
            return NotFound();
        }

        return ToResponse(book);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {

        var deletedCount = await MyBooks()
            .Where(book => book.Id == id)
            .ExecuteDeleteAsync();

        if (deletedCount == 0)
        {
            return NotFound();
        }

        return NoContent();

    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<BookResponse>> PatchStatus(int id, [FromQuery] BookStatus? status)
    {

        if (status == null) 
        {
            return BadRequest("Book status is required");
        }

        var book = await MyBooks().FirstOrDefaultAsync(book => book.Id == id);

        if (book == null) 
        {
            return NotFound();
        }

        book.Status = status.Value;
        await _db.SaveChangesAsync();   
        return ToResponse(book);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookResponse>> Put(int id, [FromBody] BookRequest request)
    {
        var book = await MyBooks().FirstOrDefaultAsync(book => book.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        book.Title = request.Title;
        book.Author = request.Author;

        await _db.SaveChangesAsync();
        return ToResponse(book);
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookResponse>> Post([FromBody] BookRequest request)
    {

        var book = new Book
        { 
            Title = request.Title, 
            Author = request.Author, 
            OwnerId = CurrentUserId 
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id },
            ToResponse(book));

    }
}
//