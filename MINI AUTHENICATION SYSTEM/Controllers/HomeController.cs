using DataAccess;
using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MINI_AUTHENICATION_SYSTEM.Models;
using System.Linq;

namespace MINI_AUTHENTICATION_SYSTEM.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDb _context;


        public HomeController(AppDb context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Index(LoginVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Categories_1.FirstOrDefault(u => u.Name == model.Username);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View(model);
            }

            bool looksHashed = !string.IsNullOrWhiteSpace(user.PasswordHash)
                               && user.PasswordHash.StartsWith("AQAAAA");

            bool ok;

            if (looksHashed)
            {
                var hasher = new PasswordHasher<Category>();
                var r = hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
                ok = r != PasswordVerificationResult.Failed;
            }
            else
            {
                ok = user.PasswordHash == model.Password;
            }

            if (!ok)
            {
                ViewBag.Error = "Invalid username or password";
                return View(model);
            }

            return RedirectToAction("Index", "Category");
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid) return View(model);

            bool exists = _context.Categories_1.Any(u => u.Name == model.Name);
            bool existsLastName = _context.Categories_1.Any(u => u.Last_Name == model.Last_name);
            if (exists)
            {
                if (existsLastName)
                {
                    ViewBag.Error = "Username and Last name already exists";
                    return View(model);



                }
        
            }

            var user = new Category
            {
                Name = model.Name,
                Last_Name = model.Last_name


            };

            var hasher = new PasswordHasher<Category>();
            user.PasswordHash = hasher.HashPassword(user, model.ConfirmPassword);

            _context.Categories_1.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
