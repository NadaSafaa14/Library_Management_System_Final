using Library_Management_System_Web.Models;

namespace Library_Management_System_Web.Repo.Interfaces
{
    public interface IBorrowRepo
    {
        public List<Borrow> GetAll(string ? status);
        public Borrow GetById(int id);
        public void Add(Borrow borrow);
        public void Update(Borrow borrow);
        public void Delete(int id);
        public void Save();
        public Borrow Details(int id);
    }
}
