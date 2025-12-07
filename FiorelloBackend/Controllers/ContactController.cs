using Microsoft.AspNetCore.Mvc;

namespace FiorelloBackend.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            //var user = HttpContext.Session.GetString("UserName");
            //var value = Request.Cookies["UserName"];
            return View();
        }
    }
}
