namespace ERP.Controllers.RouteConstraints
{
    public class IntegerRouteConstraint : IRouteConstraint
    {
        public bool Match(HttpContext httpContext, IRouter route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (values.TryGetValue(routeKey, out var routeValue) && int.TryParse(routeValue.ToString(), out var _))
            {
                // The route parameter can be successfully parsed as an integer.
                return true;
            }

            // The route parameter is not a valid integer.
            return false;
        }
    }
}
