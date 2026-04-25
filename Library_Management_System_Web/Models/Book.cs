using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Web.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        [Range(0,100,ErrorMessage = "Must be in Range 0 to 100")]
        public int AvailableCopies { get; set; }

        public List<Borrow> Borrows { get; set; } = new List<Borrow>();
    }
}
