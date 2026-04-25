using Library_Management_System_Web.Models;

namespace Library_Management_System_Web.Repo.Interfaces
{
    public interface IBookRepo
    {
        public List<Book> GetAll();
        public Book GetById(int? id);
        public void Add(Book book);
        public void Update(Book book);
        public void Delete(int id);
        public void Save();
        public Book Details(int id);
    }
}
