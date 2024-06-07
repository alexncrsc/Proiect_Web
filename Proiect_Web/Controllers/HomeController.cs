using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Web.Models;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using YourNamespace.Models;

namespace Proiect_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProductDBContext _context;

        public HomeController(ILogger<HomeController> logger, ProductDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var topSellingProducts = await _context.OrderItems
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .GroupBy(oi => new { oi.Product.Category.CategoryName, oi.ProductId })
                .Select(g => new
                {
                    CategoryName = g.Key.CategoryName,
                    Product = g.FirstOrDefault().Product,
                    SalesCount = g.Count()
                })
                .OrderByDescending(g => g.SalesCount)
                .ToListAsync();

            var topSellingProductsByCategory = topSellingProducts
                .GroupBy(p => p.CategoryName)
                .Select(g => g.First().Product)
                .ToList();

            var viewModel = new HomeViewModel
            {
                TopSellingProducts = topSellingProductsByCategory,
                RecentlyViewedProducts = GetRecentlyViewedProducts()
            };

            return View(viewModel);
        }

        private List<Product> GetRecentlyViewedProducts()
        {
            var recentlyViewedProductIds = HttpContext.Session.GetString("RecentlyViewedProducts");

            if (string.IsNullOrEmpty(recentlyViewedProductIds))
                return new List<Product>();

            var productIds = recentlyViewedProductIds.Split(',')
                .Select(id => int.Parse(id))
                .ToList();

            return _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToList();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
