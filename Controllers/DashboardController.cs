using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Dto;

namespace MyWebApp.Controllers
{
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x => new ProductDto
            {
                ProductId=x.ProductId,
                ProductName=x.ProductName,
                ProductDescription = x.ProductDescription,
                ProductPrice=x.ProductPrice,
                ProductVariation =x.ProductVariation,
            }).ToList();
            return View(list);
        }

        public IActionResult ProductForm()
        {
           return View();
        }

        public async Task<IActionResult> AddProduct(ProductDto dto)
        {
            if(dto == null)
            {
                ViewBag.ErrorMessage = "kindly Fill all the details";
                return View("ProductForm");
            }
            context.Products.Add(new Models.Product
            {
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                ProductPrice = dto.ProductPrice,
                ProductVariation = dto.ProductVariation
            });
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteProduct(int productid)
        {
            var product = await context.Products.FirstOrDefaultAsync(x => x.ProductId == productid);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult UpdateProductForm()
        {
            return View();
        }
    }
}
