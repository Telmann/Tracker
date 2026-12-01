using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Tracker.Data;
using Tracker.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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

    [HttpPost("{bookId:int}/notes")]
    public async Task<ActionResult<BookNote>> PostNote(int bookId,
        [FromBody] BookNoteRequest request) 
    {
        var bookExists = await MyBooks().AnyAsync(book => book.Id == bookId);

        if (!bookExists)
        {
            return NotFound();
        }

        var note = new BookNote
        {
            BookId = bookId,
            Text = request.Text,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Set<BookNote>().Add(note);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpGet("{bookId:int}/notes")]
    public async Task<ActionResult<List<BookNote>>> GetNotes(int bookId) 
    {
        var bookExists = await MyBooks().AnyAsync(book => book.Id == bookId);

        if (!bookExists)
        {
            return NotFound();
        }

        var notes = await _db.Set<BookNote>()
            .Where(note => note.BookId == bookId)
            .OrderBy(note => note.Id)
            .ToListAsync();

        return Ok(notes);
    }

    [HttpDelete("{bookId:int}/notes/{noteId:int}")]
    public async Task<IActionResult> DeleteNote(int bookId, int noteId) 
    {
        var bookExists = await MyBooks().AnyAsync(book => book.Id == bookId);

        if (!bookExists)
        {
            return NotFound();
        }

        var deletedCount = await _db.Set<BookNote>()
            .Where(note => note.Id == noteId && note.BookId == bookId)
            .ExecuteDeleteAsync();
        
        if (deletedCount == 0)
        {
            return NotFound();
        }

        return NoContent();
        
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll([FromQuery] BookStatus? status, [FromQuery] string? search, int page = 1, int pageSize = 8)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest("page and pageSize must be at least 1");
        }

        var offset = (page - 1L) * pageSize;

        if (offset > int.MaxValue)
        {
            return BadRequest("The requested page is too large");
        }

        var query = MyBooks();

        if (status.HasValue)
        {
            query = query
            .Where(book => book.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim()
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_");

            var pattern = $"%{term}%";

            query = query.Where(book =>
                EF.Functions.ILike(book.Title, pattern, "!") ||
                EF.Functions.ILike(book.Author, pattern, "!"));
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
            .Skip((int)offset)
            .Take(pageSize)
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