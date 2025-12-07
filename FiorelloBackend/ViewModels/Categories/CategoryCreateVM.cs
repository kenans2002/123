using System.ComponentModel.DataAnnotations;

namespace FiorelloBackend.ViewModels.Categories
{
    public class CategoryCreateVM
    {
        [Required]
        public string Name { get; set; }
    }
}
