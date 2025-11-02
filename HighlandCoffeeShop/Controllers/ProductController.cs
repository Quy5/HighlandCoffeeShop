using HighlandCoffeeShop.Data;
using HighlandCoffeeShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HighlandCoffeeShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index(
            string category,
            string searchName,
            int? rating,
            decimal? price,
            string sortOrder,
            int page = 1,
            int pageSize = 4)
        {
            var products = _context.Products.AsQueryable();

            // --- Lọc theo loại ---
            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category == category);
                ViewBag.Category = category;
            }

            // --- Tìm kiếm theo tên sản phẩm ---
            if (!string.IsNullOrEmpty(searchName))
            {
                products = products.Where(p => p.Name.Contains(searchName));
                ViewBag.Search = searchName;
            }

            // --- Lọc theo số sao ---
            if (rating.HasValue)
            {
                products = products.Where(p => p.Rating >= rating.Value);
                ViewBag.Rating = rating;
            }

            // --- Lọc theo giá tối đa ---
            if (price.HasValue)
            {
                products = products.Where(p => p.PriceM <= price.Value);
                ViewBag.Price = price;
            }

            // --- Sắp xếp ---
            switch (sortOrder)
            {
                case "rating_desc":
                    products = products.OrderByDescending(p => p.Rating);
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.PriceM);
                    break;
                default:
                    products = products.OrderBy(p => p.Id);
                    break;
            }
            ViewBag.SortOrder = sortOrder;

            // --- Phân trang ---
            int totalProducts = await products.CountAsync();

            var items = await products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            // --- AJAX Partial ---
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ProductListPartial", items);
            }

            return View(items);
        }



        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }




        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }




    }
}