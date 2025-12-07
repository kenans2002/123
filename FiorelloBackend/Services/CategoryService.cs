using FiorelloBackend.Data;
using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels.Categories;
using Microsoft.EntityFrameworkCore;
using System.CodeDom;

namespace FiorelloBackend.Services
{
    public class CategoryService: ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
           _context = context;   
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAdminAsync()
        {
            return await _context.Categories.Select(m => new CategoryVM
            {
                Id = m.Id,
                Name = m.Name,
            }).ToListAsync();
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllAsync()
        {
            return await _context.Categories.Select(m => new CategoryUIVM
            {
                Id = m.Id,
                Name = m.Name,
            }).ToListAsync();
        }
    }
}
