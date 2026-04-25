using Library_Management_System_Web.Models;

namespace Library_Management_System_Web.Repo.Interfaces
{
    public interface IMemberRepo
    {
        public List<Member> GetAll();
        public Member GetById(int id);
        public void Add(Member member);
        public void Update(Member member);
        public void Delete(int id);
        public void Save();
        public Member Details(int id);
    }
}
