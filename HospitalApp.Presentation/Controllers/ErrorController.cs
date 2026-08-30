using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        [HttpGet]
        [Route("Error/{statusCode}")]
        public IActionResult Error(int statusCode)
        {
            return statusCode switch
            {
                404 => View("404"),
                _ => View("500")
            };

        }

        [Route("Error/500")]
        public IActionResult InternalServerError()
        {
            return View("500");
        }
    }
}
