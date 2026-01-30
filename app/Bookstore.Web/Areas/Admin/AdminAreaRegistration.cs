using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Bookstore.Web.Areas.Admin
{
    public static class AdminAreaRegistration
    {
        public static void RegisterArea(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute(
                name: "Admin_default",
                pattern: "Admin/{controller}/{action}/{id}",
                defaults: new { action = "Index", id = (string)null }
            );
        }
    }
}
