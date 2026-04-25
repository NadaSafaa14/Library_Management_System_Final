using Library_Management_System_Web.Models;

namespace Library_Management_System_Web.ViewModels
{
    public class BorrowVM
    {
        public int BorrowID { get; set; }
        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public string status { get; set; }

        public int? BookId { get; set; }
        public int? MemberId { get; set; }

        public List<Member> members { get; set; } = new List<Member>();
        public List<Book> books { get; set; } = new List<Book>();
    }
}
