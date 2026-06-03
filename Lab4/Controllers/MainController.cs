using Microsoft.AspNetCore.Mvc;

namespace Lab4.Controllers
{
    // Задание 2: наш основной контроллер
    // Заменили HomeController на MainController
    public class MainController : Controller
    {
        // Задание 2, 3: метод заканчивается на 1 -> Start1
        // Задание 5, Вариант I: получаем usvar через параметр метода
        public IActionResult Start1(string? usvar)
        {
            string result;

            if (string.IsNullOrEmpty(usvar))
            {
                // Задание 5: переменная не задана
                result = "Пользовательская переменная не задана";
            }
            else
            {
                // Задание 5: передаём значение переменной
                result = usvar;
            }

            // Передаём строку в строго типизированное представление
            return View((object)result);
        }
    }
}
