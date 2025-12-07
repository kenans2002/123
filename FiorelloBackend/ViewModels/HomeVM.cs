
using FiorelloBackend.ViewModels.Blogs;
using FiorelloBackend.ViewModels.Categories;
using FiorelloBackend.ViewModels.Products;
using FiorelloBackend.Views.Sliders;

namespace FiorelloBackend.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<SliderUIVM> Sliders { get; set; }
        public SliderInfoUIVM SliderInfos { get; set; }
        public IEnumerable<BlogUIVM> Blogs { get; set; }
        public IEnumerable<CategoryUIVM>  Categories { get; set; }
        public IEnumerable<ProductUIVM> Products { get; set; }
    }
}
