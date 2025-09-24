using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Author { get; set; } = "";

        [Required]
        public string ISBN { get; set; } = "";

        public int PublishedYear { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Available copies must be 0 or more")]
        public int AvailableCopies { get; set; }
    }
}
