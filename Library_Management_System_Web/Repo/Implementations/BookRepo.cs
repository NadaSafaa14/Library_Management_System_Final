using Library_Management_System_Web.Data;
using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;

namespace Library_Management_System_Web.Repo.Implementations
{
    public class BookRepo : IBookRepo
    {
        protected readonly AppDbContext db;
        public BookRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Book book)
        {
            db.Books.Add(book);
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            db.Books.Remove(book);
        }

        public Book Details(int id)
        {
            var book = GetById(id);
            return book;
        }

        public List<Book> GetAll()
        {
            var books = db.Books.ToList();
            return books;
        }

        public Book GetById(int? id)
        {
            var book = db.Books.Find(id);
            return book;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Book book)
        {
            db.Books.Update(book);
        }
    }
}
