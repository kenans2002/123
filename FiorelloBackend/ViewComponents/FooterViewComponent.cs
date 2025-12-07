using FiorelloBackend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloBackend.ViewComponents
{
    public class FooterViewComponent:ViewComponent
    {
        private readonly ILayoutService _layoutService;
        public FooterViewComponent(ILayoutService layoutService)
        {
            _layoutService = layoutService;            
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var settings = await _layoutService.GetAllSettingAsync();
            return View(settings);
        }
    }
}
