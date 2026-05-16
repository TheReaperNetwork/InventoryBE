using Microsoft.AspNetCore.Mvc;
using InventoryApi.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryApi;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private static List<Product> _products = ProductsControllerAccessor.Products;

        // Withdraw stock
        [HttpPost("withdraw")]
        public IActionResult Withdraw(int productId, int quantity, string role)
        {
            if (role != "Staff")
                return Unauthorized("Only staff can withdraw");

            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            if (product.Quantity < quantity)
                return BadRequest("Not enough stock");

            product.Quantity -= quantity;

            return Ok(product);
        }

        // Add stock (purchase)
        [HttpPost("purchase")]
        public IActionResult Purchase(int productId, int quantity)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            product.Quantity += quantity;

            return Ok(product);
        }
    }

    // helper to share list (simple beginner workaround)
    public static class ProductsControllerAccessor
    {
        public static List<Product> Products = new();
    }
}