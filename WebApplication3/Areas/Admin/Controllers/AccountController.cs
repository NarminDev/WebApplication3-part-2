using Microsoft.AspNetCore.Mvc;
using WebApplication3.Data;
using WebApplication3.Models;
using WebApplication3.ViewModels;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly object vm;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            User user = new User()
            {
                FullName = vm.FullName,
                Username = vm.Username,
                Email = vm.Email,
                Password = vm.Password
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(LoginVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var existUser = _context.Users
                .FirstOrDefault(x =>
                    x.Username == VM.Username &&
                    x.Password == vm.Password);

            if (existUser == null)
            {
                ViewBag.Error = "Username və ya password yanlışdır";

                return View();
            }

            return RedirectToAction("Index", "Home");
        }
    }
}