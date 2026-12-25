using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSecurityManager.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        [Route("Error/{code:int}")]
        public IActionResult ErrorPage(int code)
        {
            Response.StatusCode = code;

            if (code == 404)
            {
                return View("~/Views/Shared/Error404.cshtml");
            }

            return Content($"Помилка HTTP {code}");
        }
    }
}