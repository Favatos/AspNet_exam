using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;
using Shop.ViewModels;

namespace Shop.Controllers;

[Authorize(Roles = "Admin, Manager")]
public class ShopController : Controller
{
    private readonly ShopDbContext db;
    private readonly IWebHostEnvironment env;
    private readonly ILogger<ShopController> logger;

    public ShopController(ShopDbContext db, IWebHostEnvironment env, ILogger<ShopController> logger)
    {
        this.db = db;
        this.env = env;
        this.logger = logger;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        List<Product> products = await db.Products.ToListAsync();
        return View(products);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        Product? product = await db.Products.FindAsync(id);
        if (product == null) return NotFound("Товар не найден");

        return View(product);
    }

    public IActionResult Create() => View(new CreateProductVm());

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        Product product = new()
        {
            Name = vm.Name,
            Type = vm.Type,
            Description = vm.Description,
            Price = vm.Price,
            Manufacturer = vm.Manufacturer,
            ImagePath = "/images/products/default.jpg"
        };

        if (vm.Image != null && vm.Image.Length  > 0)
        {
            string path = Path.Combine(env.WebRootPath, "images", "products");

            Directory.CreateDirectory(path);

            string ext = Path.GetExtension(vm.Image.FileName).ToLower();
            List<string> allowed = [".jpg", ".jpeg", ".png", ".webp"];
            if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("Image", "Допустимы jpg, png, webp.");
                return View(vm);
            }

            string fileName = $"{Guid.NewGuid()}{ext}";
            string filePath = Path.Combine(path, fileName);
            using var stream = System.IO.File.Create(filePath);
            await vm.Image.CopyToAsync(stream);

            product.ImagePath = $"/images/products/{fileName}";
        }

        db.Products.Add(product);
        await db.SaveChangesAsync();

        logger.LogInformation("Пользователь {User} создал товар {Product}", User.Identity?.Name, product.Name);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        Product? product = await db.Products.FindAsync(id);
        if (product == null) return NotFound("Товар не найден");

        EditProductVm vm = new()
        {
            Id = product.Id,
            Name = product.Name,
            Type = product.Type,
            Description = product.Description,
            Price = product.Price,
            Manufacturer = product.Manufacturer,
            ImagePath = product.ImagePath,
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditProductVm vm) 
    {
        if (id != vm.Id) return BadRequest("Некорректный id");
        if (!ModelState.IsValid) return View(vm);

        Product? product = await db.Products.FindAsync(vm.Id);
        if (product == null) return NotFound("Товар не найден");

        product.Name = vm.Name;
        product.Type = vm.Type;
        product.Description = vm.Description;
        product.Price = vm.Price;
        product.Manufacturer = vm.Manufacturer;

        if (vm.NewImage != null && vm.NewImage.Length > 0)
        {
            if(!string.IsNullOrWhiteSpace(product.ImagePath) && product.ImagePath != "/images/products/default.jpg")
            {
                string oldPath = Path.Combine(env.WebRootPath, product.ImagePath!.TrimStart('/').Replace('/', '\\'));

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }
                

            string path = Path.Combine(env.WebRootPath, "images", "products");

            Directory.CreateDirectory(path);

            string ext = Path.GetExtension(vm.NewImage.FileName).ToLower();
            List<string> allowed = [".jpg", ".jpeg", ".png", ".webp"];
            if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("NewImage", "Допустимы jpg, png, webp.");
                return View(vm);
            }

            string fileName = $"{Guid.NewGuid()}{ext}";
            string filePath = Path.Combine(path, fileName);
            using var stream = System.IO.File.Create(filePath);
            await vm.NewImage.CopyToAsync(stream);

            product.ImagePath = $"/images/products/{fileName}";
        }
        else if (vm.RemoveImage)
        {
            if (!string.IsNullOrWhiteSpace(product.ImagePath))
            {
                string oldPath = Path.Combine(env.WebRootPath, product.ImagePath!.TrimStart('/').Replace('/', '\\'));

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            product.ImagePath = "/images/products/default.jpg";
        }

        db.Products.Update(product);
        await db.SaveChangesAsync();

        logger.LogInformation("Пользователь {User} отредактировал товар {Product}", User.Identity?.Name, product.Name);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        Product? product = await db.Products.FindAsync(id);
        if (product == null) return NotFound("Товар не найден");

        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Product? product = await db.Products.FindAsync(id);
        if (product == null) return NotFound("Товар не найден");

        if (!string.IsNullOrWhiteSpace(product.ImagePath) && product.ImagePath != "/images/products/default.jpg")
        {
            string oldPath = Path.Combine(env.WebRootPath, product.ImagePath!.TrimStart('/').Replace('/', '\\'));

            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync();

        logger.LogWarning("Удаление товара {Id} пользователем {User}", id, User.Identity?.Name);

        return RedirectToAction(nameof(Index));
    }
}
