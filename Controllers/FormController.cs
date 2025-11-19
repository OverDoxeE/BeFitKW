using Microsoft.AspNetCore.Mvc;

namespace BeFit.Controllers
{
    public class FormController : Controller
    {
        // 1) GET /Form/Submit – pokazuje pusty formularz
        [HttpGet]
        public IActionResult Submit()
        {
            return View();
        }

        // 2) POST /Form/Submit – odbiera dane i pokazuje potwierdzenie + dane + pusty formularz
        [HttpPost]
        public IActionResult Submit(string field1, string field2, string field3)
        {
            ViewBag.Message = "Dane zostały poprawnie odebrane.";
            ViewBag.Field1 = field1;
            ViewBag.Field2 = field2;
            ViewBag.Field3 = field3;

            // Zwracamy ten sam widok – formularz będzie pusty,
            // a dane pokażemy nad nim.
            return View();
        }
    }
}
