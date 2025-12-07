using FiorelloBackend.ViewModels.Blogs;

namespace FiorelloBackend.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogUIVM>> GetAllAsync(int? take = null);
        Task<BlogDetailUIVM> GetByIdAsync(int id);
    }
}
