using Microsoft.AspNetCore.Mvc;

namespace phone.Controllers
{
    public class CategoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }

    public class HomeController : Controller
    {
        
        private static readonly List<CategoryItem> _categories = new List<CategoryItem>
        {
            new CategoryItem { Id = 0, Name = "لابتوبات", Icon = "fa-solid fa-laptop", Action = "Products" },
            new CategoryItem { Id = 1, Name = "هواتف", Icon = "fa-solid fa-mobile-screen-button", Action = "Products" },
            new CategoryItem { Id = 2, Name = "سماعات", Icon = "fa-solid fa-headphones", Action = "Products" }, 
              new CategoryItem{ Id = 3, Name = "ساعات", Icon = "fa-solid fa-headphones", Action = "Products" },
        };
public IActionResult Index()
{
   

    
    
    ViewData["Categories"] = _categories;

    return View();
}

        public IActionResult Products(int? id, string SEarchTerm)
        {
            
            var allProducts = new[]
            {
                new { Name = "Logitech Mouse", Price = 149, Image = "mouse.jpg", CategoryId = 2 },
                new { Name = "Dell Laptop", Price = 3599, Image = "laptop.jpg", CategoryId = 0 },
                new { Name = "Samsung Galaxy S26", Price = 4299, Image = "samsung.jpg", CategoryId = 1 },
                new { Name = "iPhone 16 Pro", Price = 4999, Image = "iphone.jpg", CategoryId = 1 },
                new { Name = "AirPods Pro", Price = 999, Image = "airpods.jpg", CategoryId = 2 },
                new { Name = "Apple Watch", Price = 1599, Image = "watch.jpg", CategoryId = 3 },
                new { Name = "LG Monitor", Price = 899, Image = "monitor.jpg", CategoryId = 0 },
                new { Name = "Mechanical Keyboard", Price = 299, Image = "keyboard.jpg", CategoryId = 2 },
                new { Name = "Huawei Watch GT", Price = 899, Image = "huawei_watch.jpg", CategoryId = 3 }
            };

            var filteredProducts = allProducts.AsEnumerable();

           
            if (id.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.CategoryId == id.Value);
            }
            
            else if (!string.IsNullOrEmpty(SEarchTerm))
            {
                filteredProducts = filteredProducts.Where(p => p.Name.Contains(SEarchTerm, StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.allProducts = filteredProducts.ToList();

            return View();
        }
public IActionResult Register()
{
    return View();
}
public IActionResult Details(string name, string price, string image)
{
    ViewData["ProductName"] = name;
    ViewData["ProductPrice"] = price;
    ViewData["ProductImage"] = image;
    return View();
}
        public IActionResult Privacy()
        {
            return View();
        }
    }  
} 