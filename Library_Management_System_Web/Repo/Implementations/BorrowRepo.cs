using Library_Management_System_Web.Data;
using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System_Web.Repo.Implementations
{
    public class BorrowRepo : IBorrowRepo
    {
        protected readonly AppDbContext db;
        public BorrowRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Borrow borrow)
        {
            db.Borrows.Add(borrow);
        }

        public void Delete(int id)
        {
            var b = GetById(id);
            db.Borrows.Remove(b);
        }

        public Borrow Details(int id)
        {
            var b = GetById(id);
            return b;
        }

        public List<Borrow> GetAll(string ? status)
        {
            var bb = db.Borrows
                .Include(x => x.Book)
                .Include(x => x.Member)
                .AsQueryable();

            if(status != null)
            {
                bb = bb.Where(x => x.Status == status);
            }

            return bb.ToList();
        }

        public Borrow GetById(int id)
        {
            var b = db.Borrows
                .Include(x => x.Book)
                .Include(x => x.Member)
                .FirstOrDefault(x => x.BorrowId == id);
            return b;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Borrow borrow)
        {
            db.Borrows.Update(borrow);
        }
    }
}
