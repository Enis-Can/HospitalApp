using HospitalApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles ="Manager")]
    public class AreaControllerBase(string activeMenu) : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["ActiveMenu"] = activeMenu;

            base.OnActionExecuting(context);
        }
    }
}
