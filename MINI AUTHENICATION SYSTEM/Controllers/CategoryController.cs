using DataAccess;
using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI_AUTHENICATION_SYSTEM.Models;
using System.Linq;

namespace MINI_AUTHENICATION_SYSTEM.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDb _context;
        public CategoryController(AppDb context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Category> objCategoryList = _context.Categories_1.ToList();
            return View(objCategoryList);

        }
        public IActionResult Details(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var categoryFromDb = _context.Categories_1.Find(id);
            // find data by id
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);


        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var obj = _context.Categories_1.FirstOrDefault(x => x.Id == id);
            if (obj == null) return NotFound();

            var vm = new Edit
            {
                Id = obj.Id,
                Name = obj.Name,
                lastName = obj.Last_Name
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Edit vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var obj = _context.Categories_1.FirstOrDefault(x => x.Id == vm.Id);
            if (obj == null) return NotFound();

            obj.Name = vm.Name;
            obj.Last_Name = vm.lastName;

            if (!string.IsNullOrWhiteSpace(vm.Password))
            {
                var hasher = new PasswordHasher<Category>();
                obj.PasswordHash = hasher.HashPassword(obj, vm.Password);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var obj = _context.Categories_1.FirstOrDefault(x => x.Id == id);
            if (obj == null)
                return NotFound();
            TempData["success"] = "Category deleted successfully";

            _context.Categories_1.Remove(obj);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }





        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Category obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }
            obj.Id = 0;
            TempData["success"] = "Category created successfully";
            _context.Categories_1.Add(obj);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult logout()
        {
            return RedirectToAction("Index");
        }
    }
}

