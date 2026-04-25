using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Web.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required]
        public string MemberName { get; set; }
        [Required]
        [EmailAddress]
        public string MemberEmail { get; set; }

        public List<Borrow> Borrows { get; set; } = new List<Borrow>();

    }
}
