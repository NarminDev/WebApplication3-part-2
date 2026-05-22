using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Yalnız Admin rolu olanlar girə bilsin
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context) { _context = context; }

        // Read (List)
        public IActionResult Index() => View(_context.Products.ToList());

        // Create (Get)
        public IActionResult Create() => View();

        // Create (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid) // Tam Validation yoxlanışı
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // ==================== EDIT (YENİLƏMƏ) ====================

        // 1. Edit (Get) - Mövcud məlumatları formaya doldurmaq üçün
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            // Həm ID yoxlanılır, həm də əvvəldən soft delete olunub-olunmadığı
            var product = _context.Products.FirstOrDefault(p => p.Id == id && !p.IsDeleted);

            if (product == null) return NotFound();

            return View(product);
        }

        // 2. Edit (Post) - Formdan gələn yeni məlumatları bazada yeniləmək üçün
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid) // Tapşırıqdakı Validation tələbi
            {
                try
                {
                    _context.Update(product);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }


        // ==================== SOFT DELETE (SİLMƏ) ====================

        // Soft Delete (Post/Get) - Bazadan fiziki silmir, statusu dəyişir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            // Hard delete (_context.Products.Remove) əvəzinə Soft Delete edirik:
            product.IsDeleted = true;

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
