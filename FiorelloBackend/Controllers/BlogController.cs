using FiorelloBackend.Data;
using FiorelloBackend.Models;
using FiorelloBackend.Services.Interfaces;
using FiorelloBackend.ViewModels.Blogs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FiorelloBackend.Controllers
{
    public class BlogController : Controller
    {
       
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        { 
            _blogService = blogService;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _blogService.GetAllAsync()); 
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            BlogDetailUIVM blog = await _blogService.GetByIdAsync((int)id);
            if(blog is null)
            {
                return NotFound();
            }
            return View(blog);
        }
    }
}
