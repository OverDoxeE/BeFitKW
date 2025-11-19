using Microsoft.AspNetCore.Mvc;

namespace BeFit.Controllers
{
    public class ImageController : Controller
    {
        // /Image/Show?name=cat.jpg
        public IActionResult Show(string name)
        {
            ViewBag.ImageName = name;
            return View();
        }
    }
}
