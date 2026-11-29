namespace Tracker.Models
{
    public class Book
    {
        public string? OwnerId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";

        public BookStatus Status { get; set; } = BookStatus.ToRead;
    }
}
