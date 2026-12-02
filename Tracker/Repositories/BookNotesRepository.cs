using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using Tracker.Data;
using Tracker.Models;

namespace Tracker.Repositories
{
    public class BookNotesRepository
    {
        private readonly BooksDbContext _dbContext;

        public BookNotesRepository(BooksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<BookNote?> FindOwnedNoteAsync(int bookId, int noteId, string ownerId)
        {
            return _dbContext.Set<BookNote>().FirstOrDefaultAsync(note =>
            note.Id == noteId &&
            note.BookId == bookId &&
            _dbContext.Books.Any(book => book.Id == note.BookId && book.OwnerId == ownerId));
        }

        public Task<int> DeleteOwnedNoteAsync(int bookId, int noteId, string ownerId )
        {
            return _dbContext.Set<BookNote>()
            .Where(note => 
            note.Id == noteId &&
            note.BookId == bookId && 
            _dbContext.Books.Any(book => book.Id == note.BookId && book.OwnerId == ownerId))
            .ExecuteDeleteAsync(); 
        }

        public Task<List<BookNote>> FindAllOwnedNotesAsync(int bookId, string ownerId)
        {
            return _dbContext.Set<BookNote>().Where(note =>
            note.BookId == bookId &&
            _dbContext.Books.Any(book => book.Id == note.BookId && book.OwnerId == ownerId))
                .OrderBy(note => note.Id).ToListAsync();
        }

        public Task<bool> BookBelongsToUserAsync(int bookId, string ownerId)
        {
            return _dbContext.Books.AnyAsync(book =>
                book.Id == bookId && book.OwnerId == ownerId);
        }

        public void CreateNoteAsync(BookNote note)
        {
            _dbContext.Set<BookNote>().Add(note); 
        }

        public Task SaveChangesAsync() => _dbContext.SaveChangesAsync();
    }
}
