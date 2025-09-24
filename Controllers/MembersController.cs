using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class MembersController : Controller
    {
        private readonly LibraryService _lib;
        public MembersController(LibraryService lib) => _lib = lib;

        public IActionResult Index()
        {
            var members = _lib.GetMembers();
            return View(members);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            if (!ModelState.IsValid) return View(member);

            var err = _lib.AddMember(member);
            if (err != null)
            {
                ModelState.AddModelError(string.Empty, err);
                return View(member);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
