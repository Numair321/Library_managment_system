using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryService _lib;
        public HomeController(LibraryService lib) => _lib = lib;

        public IActionResult Index()
        {
            var model = _lib.GetBorrowingsDetailed();
            return View(model);
        }
    }
}
