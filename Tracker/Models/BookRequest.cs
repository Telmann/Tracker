using System.ComponentModel.DataAnnotations;

namespace Tracker.Models

{
    public class BookRequest
    {
        [Required]
        public required string Title {  get; set; } 

        [Required]
        public required string Author { get; set; }
    }
}
