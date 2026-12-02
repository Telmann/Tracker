using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Tracker.Data;
using Tracker.Models;
using Tracker.Services;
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

    private readonly BookNotesService _notes;

    private readonly BookService _books;

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("User doesnt have ID");

    private readonly BooksDbContext _db;
    public BookController(BooksDbContext db, BookNotesService notes, BookService books)
    {
        _db = db;
        _notes = notes;
        _books = books;
    }

    [HttpPatch("{bookId:int}/notes/{noteId:int}")] //
    public async Task<ActionResult<BookNote>> PatchNote([FromBody] BookNoteRequest request, [FromRoute] int bookId, [FromRoute] int noteId)
    {
        var note = await _notes.UpdateTextAsync(bookId, noteId, CurrentUserId, request.Text);

        if (note is null) 
        {
            return NotFound();
        }
        return Ok(note);
    }


    [HttpPost("{bookId:int}/notes")]
    public async Task<ActionResult<BookNote>> PostNote(int bookId,
        [FromBody] BookNoteRequest request) 
    {
        var note = await _notes.PostBookNoteAsync(bookId, request.Text, CurrentUserId);
        if (note is null)
        {
            return NotFound();
        }

        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpGet("{bookId:int}/notes")]
    public async Task<ActionResult<List<BookNote>>> GetNotes(int bookId) 
    {
        var notes = await _notes.GetBookNotesAsync(bookId, CurrentUserId);
        if (notes is null)
        {
            return NotFound();
        }

        return Ok(notes);
    }

    [HttpDelete("{bookId:int}/notes/{noteId:int}")]
    public async Task<IActionResult> DeleteNote(int bookId, int noteId) 
    {
        bool deleted = await _notes.DeleteNoteAsync(bookId, noteId, CurrentUserId);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll(
        [FromQuery] BookStatus? status, [FromQuery] string? search, int page = 1, int pageSize = 8)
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

        var books = await _books.GetBooksAsync(
            CurrentUserId, status, search, (int)offset, pageSize);

        return Ok(books.Select(ToResponse).ToList());

    }

    [HttpGet("{bookId:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int bookId)
    {
        var book = await _books.GetBookAsync(bookId, CurrentUserId);

        if (book is null)
        {
            return NotFound();
        }

        return ToResponse(book);
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> Delete(int bookId)
    {

        bool deleted = await _books.DeleteBookAsync(bookId, CurrentUserId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();

    }

    [HttpPatch("{bookId:int}/status")]
    public async Task<ActionResult<BookResponse>> PatchStatus(int bookId, [FromQuery] BookStatus? status)
    {

        if (status == null)
        {
            return BadRequest("Book status is required");
        }

        var book = await _books.UpdateStatusAsync(bookId, CurrentUserId, status.Value);

        if (book == null)
        {
            return NotFound();
        }

        return ToResponse(book);
    }

    [HttpPut("{bookId:int}")]
    public async Task<ActionResult<BookResponse>> Put(int bookId, [FromBody] BookRequest request)
    {
        var book = await _books.UpdateBookAsync(
            bookId, CurrentUserId, request.Title, request.Author);

        if (book == null)
        {
            return NotFound();
        }
        
        return ToResponse(book);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookResponse>> Post([FromBody] BookRequest request)
    {
        var book = await _books.PostBookAsync(request.Title, request.Author, CurrentUserId);

        return CreatedAtAction(
            nameof(GetById),
            new { bookId = book.Id },
            ToResponse(book));

    }
}
//