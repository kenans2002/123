using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels;
using FiorelloBackend.ViewModels.Baskets;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FiorelloBackend.ViewComponents
{
    public class HeaderViewComponent: ViewComponent
    {
        private readonly ILayoutService _layoutService;
        public HeaderViewComponent(ILayoutService layoutService)
        {
            _layoutService = layoutService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<BasketUIVM> basketDatas = [];
            if (Request.Cookies["basket"] != null)
            {
                basketDatas = JsonConvert.DeserializeObject<List<BasketUIVM>>(Request.Cookies["basket"]);

            }
            int basketCount = basketDatas.Sum(m => m.ProductCount);
            decimal totalPrice = basketDatas.Sum(m => m.ProductPrice * m.ProductCount);
            var settings = await _layoutService.GetAllSettingAsync();
            var model = new HeaderVM()
            {
                BasketProductcount = basketCount,
                Phone = settings["Phone"],
                HeaderLogo = settings["HeaderLogo"],
                TotalPrice = totalPrice,

            };
            return View(model);
        }
    }
}
