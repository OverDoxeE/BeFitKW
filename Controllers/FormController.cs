using Microsoft.AspNetCore.Mvc;

namespace BeFit.Controllers
{
    public class FormController : Controller
    {
        [HttpGet]
        public IActionResult Submit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit(string field1, string field2, string field3)
        {
            ViewBag.Message = "Dane zostały poprawnie odebrane.";
            ViewBag.Field1 = field1;
            ViewBag.Field2 = field2;
            ViewBag.Field3 = field3;


            return View();
        }
    }
}
