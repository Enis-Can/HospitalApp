using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HospitalApp.Presentation.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles ="Doctor")]
    public class DoctorControllerBase(string activeMenu) : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["ActiveMenu"] = activeMenu;
            base.OnActionExecuting(context);
        }
    }
}
