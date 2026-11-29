
namespace Tracker.Models

{
    public class BookResponse
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public BookStatus Status { get; set; }
    }
}
