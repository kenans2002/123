using FiorelloBackend.Data;
using FiorelloBackend.Models;
using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels.Blogs;
using Microsoft.EntityFrameworkCore;

namespace FiorelloBackend.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        public BlogService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BlogUIVM>> GetAllAsync(int? take = null)
        {
            var blogs = await _context.Blogs.Include(img => img.Images)
                                                           .OrderByDescending(id => id.Id)
                                                           .Select(m => new BlogUIVM
                                                           {
                                                               Id = m.Id,
                                                               Tirtle = m.Tirtle,
                                                               Description = m.Description,
                                                               Date = m.Date,
                                                               Image = m.Images.FirstOrDefault(m => m.IsMain).Image
                                                           }).ToListAsync();

            return take is null ? blogs : blogs.Take((int)take);
        }

        public async Task<BlogDetailUIVM> GetByIdAsync(int id)
        {
            Blog? blog = await _context.Blogs.Include(img => img.Images)
                                            .FirstOrDefaultAsync(m => m.Id == id);
            return new BlogDetailUIVM
            {
                Tirtle = blog.Tirtle,
                Date = blog.Date,
                Description = blog.Description,
                Image = blog.Images.Select(m => new BlogImageUIVM
                {
                    Image = m.Image,
                    IsMain = m.IsMain,
                }).ToList()
            };
        }
    }
}
