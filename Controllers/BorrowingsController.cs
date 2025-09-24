using System.Linq;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagement.Controllers
{
    public class BorrowingsController : Controller
    {
        private readonly LibraryService _lib;
        public BorrowingsController(LibraryService lib) => _lib = lib;

        public IActionResult Index()
        {
            var items = _lib.GetBorrowingsDetailed();
            return View(items);
        }

        public IActionResult Borrow()
        {
            ViewBag.Members = new SelectList(_lib.GetMembers(), "MemberId", "Name");
            ViewBag.Books = new SelectList(_lib.GetBooks().Where(b => b.AvailableCopies > 0), "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Borrow(string memberId, int bookId)
        {
            var err = _lib.BorrowBook(memberId, bookId);
            if (err != null)
            {
                ModelState.AddModelError(string.Empty, err);
                ViewBag.Members = new SelectList(_lib.GetMembers(), "MemberId", "Name", memberId);
                ViewBag.Books = new SelectList(_lib.GetBooks().Where(b => b.AvailableCopies > 0), "Id", "Title", bookId);
                return View();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(string memberId, int bookId)
        {
            var err = _lib.ReturnBook(memberId, bookId);
            if (err != null) TempData["Error"] = err;
            return RedirectToAction(nameof(Index));
        }
    }
}
