using Microsoft.AspNetCore.Routing;

namespace Lab4.Constraints
{
    // Задание 6: пользовательское ограничение маршрута
    // Реализует IRouteConstraint
    // Ограничение: action должен заканчиваться на цифру 1
    public class ActionEndsWithOneConstraint : IRouteConstraint
    {
        public bool Match(
            HttpContext? httpContext,
            IRouter? route,
            string routeKey,
            RouteValueDictionary values,
            RouteDirection routeDirection)
        {
            if (!values.ContainsKey(routeKey))
                return false;

            string? value = values[routeKey]?.ToString();

            if (string.IsNullOrEmpty(value))
                return false;

            // Проверяем что action заканчивается на 1
            return value.EndsWith("1");
        }
    }
}
