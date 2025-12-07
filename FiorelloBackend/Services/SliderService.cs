using FiorelloBackend.Data;
using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.Views.Sliders;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace FiorelloBackend.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
           var data = await _context.Sliders.Select(m => new SliderUIVM
            {

                Image = m.Image,
            }).ToListAsync();
            return data;
        }
         
        public async Task<SliderInfoUIVM> GetInfoAsync()
        {
           var data = await _context.SliderInfos.Select(m => new SliderInfoUIVM
            {
                Title = m.Title,
                Description = m.Description,
                Img = m.Img,
            }).FirstOrDefaultAsync();
            return data;
        }
    }
}
