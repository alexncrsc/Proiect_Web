using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proiect_Web.Models;
using System.Collections.Generic;
using System.Linq;
using YourNamespace.Models;

namespace Proiect_Web.Controllers
{
	public class CartController : Controller
	{
		private readonly ProductDBContext _dbContext;

		public CartController(ProductDBContext dbContext)
		{
			_dbContext = dbContext;
		}

		public IActionResult Index()
		{
			var cart = GetCart();
			return View(cart);
		}

		public IActionResult AddToCart(int productId)
		{
			var product = _dbContext.Products.FirstOrDefault(p => p.ProductId == productId);
			if (product != null)
			{
				if (product.ViewCount == 0)
				{
					TempData["ErrorMessage"] = "This product is out of stock and cannot be added to the cart.";
					return RedirectToAction("Index", "Products");
				}

				var cart = GetCart();
				var cartItem = cart.FirstOrDefault(ci => ci.ProductId == productId);
				if (cartItem == null)
				{
					cart.Add(new CartItem
					{
						ProductId = productId,
						Product = product,
						Quantity = 1
					});
				}
				else
				{
					cartItem.Quantity++;
				}
				SaveCart(cart);
			}
			return RedirectToAction("Index", "Cart");
		}

		public IActionResult RemoveFromCart(int productId)
		{
			var cart = GetCart();
			var cartItem = cart.FirstOrDefault(ci => ci.ProductId == productId);
			if (cartItem != null)
			{
				cart.Remove(cartItem);
				SaveCart(cart);
			}
			return RedirectToAction("Index", "Cart");
		}

		private List<CartItem> GetCart()
		{
			var cart = HttpContext.Session.GetString("Cart");
			if (cart == null)
			{
				return new List<CartItem>();
			}
			return JsonConvert.DeserializeObject<List<CartItem>>(cart);
		}

		private void SaveCart(List<CartItem> cart)
		{
			HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
		}
	}

	public class CartItem
	{
		public int ProductId { get; set; }
		public Product Product { get; set; }
		public int Quantity { get; set; }
	}
}
