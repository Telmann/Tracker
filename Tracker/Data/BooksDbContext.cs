using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Tracker.Models;

namespace Tracker.Data
{
    public class BooksDbContext : IdentityDbContext<IdentityUser> 
    {
        public BooksDbContext(DbContextOptions<BooksDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Book>()
                .HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(book => book.OwnerId);

            builder.Entity<BookNote>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(note => note.BookId);
        }
        public DbSet<Book> Books => Set<Book>();
    }
}
