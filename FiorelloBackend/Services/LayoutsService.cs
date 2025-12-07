using FiorelloBackend.Data;
using FiorelloBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FiorelloBackend.Services
{
    
    
    public class LayoutsService:ILayoutService
    {
        private readonly AppDbContext _context;
        public LayoutsService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Dictionary<string, string>> GetAllSettingAsync()
        {
             return await _context.Settings.ToDictionaryAsync(x => x.Key, x => x.Valuey);
            
        }
    }
}
