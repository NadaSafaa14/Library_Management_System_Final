using Library_Management_System_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System_Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Member> Members { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrow> Borrows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasMany(x => x.Borrows)
                .WithOne(x => x.Book)
                .HasForeignKey(x => x.BookId);

            modelBuilder.Entity<Member>()
                .HasMany(x => x.Borrows)
                .WithOne(x => x.Member)
                .HasForeignKey(x => x.MemberId);
        }
    }
}
