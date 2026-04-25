using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library_Management_System_Web.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }
        [DataType(DataType.Date)]
        public DateOnly BorrowDate { get; set; }
        [DataType(DataType.Date)]
        public DateOnly ReturnDate { get; set; }
        [Required]
        public string Status { get; set; }
        public int? BookId { get; set; }
        [ForeignKey("BookId")]
        public Book? Book { get; set; }
        public int? MemberId { get; set; }
        [ForeignKey("MemberId")]
        public Member? Member { get; set; }
        // //
    }
}
