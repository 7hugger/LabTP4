using Microsoft.AspNetCore.Mvc;

namespace Lab4.Areas.MyArea.Controllers
{
    // Задание 7: контроллер внутри области MyArea
    [Area("MyArea")]
    public class AreaHomeController : Controller
    {
        // Задание 7: метод Index
        public IActionResult Index()
        {
            return View();
        }
    }
}
