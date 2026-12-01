namespace Tracker.Models
{
    public class BookNote
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
