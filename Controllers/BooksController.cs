using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryService _lib;
        public BooksController(LibraryService lib) => _lib = lib;

        public IActionResult Index()
        {
            var books = _lib.GetBooks();
            return View(books);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);

            var err = _lib.AddBook(book);
            if (err != null)
            {
                ModelState.AddModelError(string.Empty, err);
                return View(book);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
