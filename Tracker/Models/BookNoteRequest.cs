using System.ComponentModel.DataAnnotations;

namespace Tracker.Models
{
    public class BookNoteRequest
    {
        [Required]
        public required string Text { get; set; }   
    }
}
