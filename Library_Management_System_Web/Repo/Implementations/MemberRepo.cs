using Library_Management_System_Web.Data;
using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;

namespace Library_Management_System_Web.Repo.Implementations
{
    public class MemberRepo : IMemberRepo
    {
        protected readonly AppDbContext db;
        public MemberRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Member member)
        {
            db.Members.Add(member);
        }

        public void Delete(int id)
        {
            var m = GetById(id);
            db.Members.Remove(m);
        }

        public Member Details(int id)
        {
            var m = GetById(id);
            return m;
        }

        public List<Member> GetAll()
        {
            var mm = db.Members.ToList();
            return mm;
        }

        public Member GetById(int id)
        {
            var m = db.Members.Find(id);
            return m;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Member member)
        {
            db.Members.Update(member);
        }
    }
}
