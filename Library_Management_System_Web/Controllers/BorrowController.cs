using Library_Management_System_Web.Models;
using Library_Management_System_Web.Repo.Interfaces;
using Library_Management_System_Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System_Web.Controllers
{
    public class BorrowController : Controller
    {
        protected readonly IBorrowRepo borrowRepo ;
        protected readonly IBookRepo bookRepo ;
        protected readonly IMemberRepo memberRepo ;

        public BorrowController(IBorrowRepo borrowRepo , IBookRepo bookRepo , IMemberRepo member)
        {
            this.borrowRepo = borrowRepo;
            this.bookRepo = bookRepo;
            this.memberRepo = member;
        }
        public IActionResult Index(string ? status)
        {
            var b = borrowRepo.GetAll(status);
            return View(b);
        }
        public IActionResult Details(int id)
        {
            var b = borrowRepo.Details(id);
            return View(b);
        }
        public IActionResult Add()
        {
            var vm = new BorrowVM
            {
                books = bookRepo.GetAll().Where(x => x.AvailableCopies > 0).ToList(),
                members = memberRepo.GetAll(),
                BorrowDate = DateOnly.FromDateTime(DateTime.Today),
                ReturnDate = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(vm);                        
        }
        [HttpPost]
        public IActionResult Add(BorrowVM vm)
        {
            var borrow = new Borrow
            {
                BorrowDate = vm.BorrowDate,
                ReturnDate = vm.ReturnDate,
                BookId = vm.BookId,
                MemberId = vm.MemberId,
                Status = "Borrowed"
            };
            
            borrowRepo.Add(borrow);
            borrowRepo.Save();
            var book = bookRepo.GetById(vm.BookId);
            book.AvailableCopies--;
            bookRepo.Save();
            return RedirectToAction("Index");
            
        }
        public IActionResult Return(int id)
        {
            var b = borrowRepo.GetById(id);

            b.Status = "Returned";

            var book = bookRepo.GetById(b.BookId);

            book.AvailableCopies++;

            borrowRepo.Save();
            bookRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            borrowRepo.Delete(id);
            borrowRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
