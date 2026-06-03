using Lab4.Constraints;

var builder = WebApplication.CreateBuilder(args);

// Подключаем MVC с поддержкой областей
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

// Задание 7, 8: Сначала регистрируем маршрут области
// Это даёт ей более высокий приоритет
app.MapControllerRoute(
    name: "MyArea_default",
    pattern: "MyArea/{controller=AreaHome}/{action=Index}/{id?}",
    defaults: new { area = "MyArea" },
    constraints: null,
    dataTokens: new { area = "MyArea" }
).WithMetadata(new Microsoft.AspNetCore.Mvc.AreaAttribute("MyArea"));

// Задание 3, Вариант Б:
// Статический сегмент "lab" стоит ВТОРЫМ
// {controller}/lab/{action}/{usvar?}
// usvar - необязательная переменная
app.MapControllerRoute(
    name: "MyRoute",
    pattern: "{controller}/lab/{action}/{usvar?}",
    defaults: new { controller = "Main", action = "Start1" },
    constraints: new { action = new ActionEndsWithOneConstraint() }
);

// Задание 2: маршрут по умолчанию
// Заменили Home/Index на Main/Start1
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Start1}/{id?}"
);

app.Run();
