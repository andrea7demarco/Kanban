using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace proyecto.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Verificar si el usuario está autenticado usando User.Identity
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                context.Result = RedirectToAction("Index", "Login");
            }

            base.OnActionExecuting(context);
        }

        // Método para verificar si el usuario está autenticado
        protected bool IsAuthenticated()
        {
            return User.Identity?.IsAuthenticated ?? false;
        }

        // Método para verificar si el usuario tiene un rol específico
        protected bool IsInRole(string role)
        {
            return User.IsInRole(role);
        }
    }
}