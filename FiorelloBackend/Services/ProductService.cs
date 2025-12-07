using FiorelloBackend.Data;
using FiorelloBackend.Models;
using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels.Products;
using Microsoft.EntityFrameworkCore;

namespace FiorelloBackend.Services
{
   
    public class ProductService: IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            return await _context.Products.Include(m => m.ProductImages)
                                           .Select(m => new ProductUIVM
                                           {
                                               Id = m.Id,
                                               Name = m.Name,
                                               Price = m.Price,
                                               CategoryId = m.CategoryId,
                                               Image = m.ProductImages.FirstOrDefault(m => m.IsMain).Img,
                                           }).ToListAsync();
        }

        public async Task<decimal> GetPriceByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            return product.Price;
        }
    }
}
