using FiorelloBackend.ViewModels.Categories;

namespace FiorelloBackend.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllAsync();
        Task<IEnumerable<CategoryVM>> GetAllAdminAsync();
    }
}
