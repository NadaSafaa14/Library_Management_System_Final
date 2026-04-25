using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System_Web.Controllers
{
    public class BookController : Controller
    {
        protected readonly IBookRepo bookRepo;
        public BookController(IBookRepo bookRepo)
        {
            this.bookRepo = bookRepo;
        }
        public IActionResult Index()
        {
            var books = bookRepo.GetAll();
            return View(books);
        }
        public IActionResult Details(int id)
        {
            var book = bookRepo.Details(id);
            return View(book);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Book book)
        {
            if(ModelState.IsValid)
            {
                bookRepo.Add(book);
                bookRepo.Save();
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Update(int id)
        {
            var book = bookRepo.GetById(id);
            return View(book);
        }
        [HttpPost]
        public IActionResult Update(Book book)
        {
            if (ModelState.IsValid)
            {
                bookRepo.Update(book);
                bookRepo.Save();
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Delete(int id)
        {
            bookRepo.Delete(id);
            bookRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
