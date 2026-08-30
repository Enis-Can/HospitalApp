using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HospitalApp.Presentation.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles ="Patient")]
    public abstract class PatientControllerBase(string activeMenu) : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["ActiveMenu"] = activeMenu;

            base.OnActionExecuting(context);
        }
    }
}
