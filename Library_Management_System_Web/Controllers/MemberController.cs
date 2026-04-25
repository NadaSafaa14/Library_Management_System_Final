using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System_Web.Controllers
{
    public class MemberController : Controller
    {
        protected readonly IMemberRepo memberRepo;
        public MemberController(IMemberRepo memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public IActionResult Index()
        {
            var mm = memberRepo.GetAll();
            return View(mm);
        }
        public IActionResult Details(int id)
        {
            var m = memberRepo.Details(id);
            return View(m);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Member member)
        {
            if(ModelState.IsValid)
            {
                memberRepo.Add(member);
                memberRepo.Save();
                return RedirectToAction("Index");   
            }
            return View(member);
        }
        public IActionResult Update(int id)
        {
            var m = memberRepo.GetById(id);
            return View(m);
        }
        [HttpPost]
        public IActionResult Update(Member member)
        {
            if(ModelState.IsValid)
            {
                memberRepo.Update(member);
                memberRepo.Save();
                return RedirectToAction("Index");
            }
            return View(member);
        }
        public IActionResult Delete(int id)
        {
            memberRepo.Delete(id);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
