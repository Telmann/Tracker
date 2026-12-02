using Microsoft.AspNetCore.Mvc;
using Tracker.Models;
using Tracker.Repositories;

namespace Tracker.Services;

public class BookNotesService
{
    private readonly BookNotesRepository _repository;

    public BookNotesService(BookNotesRepository repository)
    {
        _repository = repository;
    }

    public async Task<BookNote?> UpdateTextAsync(
        int bookId, int noteId, string ownerId, string text)
    {
        var note = await _repository.FindOwnedNoteAsync(bookId, noteId, ownerId);

        if (note is null)
        {
            return null;
        }

        note.Text = text;
        await _repository.SaveChangesAsync();

        return note;
    }

    public async Task<bool> DeleteNoteAsync(
        int bookId, int noteId, string ownerId)
    {
        var deletedCount = await _repository.DeleteOwnedNoteAsync(bookId, noteId, ownerId);
        return deletedCount > 0;
    }

    public async Task<List<BookNote>?> GetBookNotesAsync(int bookId, string ownerId)
    {
        var bookExists = await _repository.BookBelongsToUserAsync(bookId, ownerId);

        if (!bookExists)
        {
            return null;
        }

        var notes = await _repository.FindAllOwnedNotesAsync(bookId, ownerId);
        return notes; 
    }

    public async Task<BookNote?> PostBookNoteAsync(int bookId, string text, string ownerId)
    {
        var bookExists = await _repository.BookBelongsToUserAsync(bookId, ownerId); 

        if (!bookExists)
        {
            return null;
        }

        var note = new BookNote
        {
            BookId = bookId,
            Text = text,
            CreatedAt = DateTime.UtcNow,
        };

        _repository.CreateNoteAsync(note);
        await _repository.SaveChangesAsync();

        return note;
    }

}