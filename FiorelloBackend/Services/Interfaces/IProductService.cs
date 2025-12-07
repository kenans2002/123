using FiorelloBackend.Models;
using FiorelloBackend.ViewModels.Products;

namespace FiorelloBackend.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
        Task<decimal> GetPriceByIdAsync(int id);
    }
}
