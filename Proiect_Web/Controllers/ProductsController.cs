using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Models;
using Microsoft.Extensions.Logging; // Added this line
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;



public class ProductsController : Controller
{
    private readonly ProductDBContext _context;
    private readonly ILogger<ProductsController> _logger; // Added this line

    public ProductsController(ProductDBContext context, ILogger<ProductsController> logger) // Modified this line
    {
        _context = context;
        _logger = logger; // Added this line
    }

    // GET: Products
    public async Task<IActionResult> Index()
    {
        _logger.LogInformation("Getting list of products");
        var products = await _context.Products.ToListAsync();
        return View(products);
    }

    // GET: Products/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        _logger.LogInformation($"Details action hit with id: {id}");
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName");
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,ProductName,Description,Price,CategoryId,ViewCount")] Product product)
    {
        _logger.LogInformation("Create POST action hit");
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
        return View(product);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        _logger.LogInformation($"Edit GET action hit with id: {id}");
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
        return View(product);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProductId,ProductName,Description,Price,CategoryId,ViewCount")] Product product)
    {
        try
        {
            _logger.LogInformation($"Edit POST action hit with id: {id}");

            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Product updated successfully");
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while editing product");
            throw;
        }
    }


    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        _logger.LogInformation($"Delete GET action hit with id: {id}");
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.ProductId == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        _logger.LogInformation($"Delete POST action hit with id: {id}");
        var product = await _context.Products.FindAsync(id);
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.ProductId == id);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddReview(int productId, string content, int rating)
    {
        var review = new Review
        {
            ProductId = productId,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Content = content,
            Rating = rating
        };

        ReviewStorage.AddReview(review);

        return RedirectToAction("Details", new { id = productId });
    }

    public async Task<IActionResult> AddReview(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        var reviews = ReviewStorage.GetReviewsForProduct(id.Value);
        ViewBag.Reviews = reviews;

        return View(product);
    }

    public async Task<IActionResult> CategoryProducts(string categoryName, string sortOrder, int page = 1)
    {
        int pageSize = 5;

        var productsQuery = _context.Products.Where(p => p.Category.CategoryName == categoryName);

        // Sorting
        switch (sortOrder)
        {
            case "price_asc":
                productsQuery = productsQuery.OrderBy(p => p.Price);
                break;
            case "price_desc":
                productsQuery = productsQuery.OrderByDescending(p => p.Price);
                break;
            case "name_asc":
                productsQuery = productsQuery.OrderBy(p => p.ProductName);
                break;
            case "name_desc":
                productsQuery = productsQuery.OrderByDescending(p => p.ProductName);
                break;
            default:
                productsQuery = productsQuery.OrderBy(p => p.ProductId);
                break;
        }

        var products = await productsQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalProducts = await productsQuery.CountAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);
        ViewBag.CategoryName = categoryName;
        ViewBag.SortOrder = sortOrder;

        return View(products);
    }

    
    public async Task<IActionResult> Haina()
    {
        var hainaProducts = await _context.Products
            .Where(p => p.Category.CategoryName == "Haina")
            .ToListAsync();

        return View("Haina", hainaProducts);
    }


    public async Task<IActionResult> Casa()
    {
        var casaProducts = await _context.Products
            .Where(p => p.Category.CategoryName == "Casa")
            .ToListAsync();

        return View("Haina", casaProducts);
    }

    public async Task<IActionResult> Auto()
    {
        var autoProducts = await _context.Products
            .Where(p => p.Category.CategoryName == "Auto")
            .ToListAsync();

        return View("Haina", autoProducts);
    }


}
