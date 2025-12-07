using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels;
using FiorelloBackend.ViewModels.Baskets;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;


namespace FiorelloBackend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISliderService _sliderService;
        private readonly IBlogService _blogService;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public HomeController(ISliderService sliderService, 
                              IBlogService blogService,
                              ICategoryService categoryService,
                              IProductService productService)
        {
            _blogService = blogService;
            _sliderService = sliderService;
            _categoryService = categoryService;
            _productService = productService;
        }
        public async Task<IActionResult> Index()
        {
            //HttpContext.Session.SetString("UserName", "John");
            //Response.Cookies.Append("UserName", "JohnDoe");
            HomeVM model = new HomeVM()
            {
                Sliders = await _sliderService.GetAllAsync(),
                SliderInfos = await _sliderService.GetInfoAsync(),
                Blogs = await _blogService.GetAllAsync(3),
                Categories = await _categoryService.GetAllAsync(),
                Products = await _productService.GetAllAsync(),
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddProductToBasket(int id)
        {
            List<BasketUIVM> basketDatas = [];
            if (Request.Cookies["basket"] != null)
            {
                basketDatas = JsonConvert.DeserializeObject<List<BasketUIVM>>(Request.Cookies["basket"]);

            }
            decimal price = await _productService.GetPriceByIdAsync(id);
            var data = basketDatas.FirstOrDefault(p => p.ProductId == id);
            if (data is not null)
            {
                data.ProductCount++;
            }
            else
            {
                basketDatas.Add(new BasketUIVM { ProductId = id, ProductCount = 1, ProductPrice = price });
            }
               
               Response.Cookies.Append("basket", JsonConvert.SerializeObject(basketDatas));
               return RedirectToAction(nameof(Index));
        }
    }
}
