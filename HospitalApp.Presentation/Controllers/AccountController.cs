using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Patient;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Presentation.Controllers
{
    public class AccountController(IAuthService authService) : Controller
    {
        private readonly IAuthService _authService = authService;
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Patient")) return RedirectToAction("Index", "Home", new { area = "Patient" });
                if (User.IsInRole("Doctor")) return RedirectToAction("Index", "Home", new { area = "Doctor" });
                if (User.IsInRole("Manager")) return RedirectToAction("Index", "Home", new { area = "Manager" });
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if(!ModelState.IsValid)
                return View(loginVM);
            var loginDTO = new LoginDto()
            {
                Email = loginVM.Email,
                Password = loginVM.Password
            };
            var result = await _authService.LoginAsync(loginDTO);
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(new LoginVM() { Email = loginVM.Email, Password = string.Empty});
            }
            else
            {
                return RedirectToAction("Index", "Home", new { area = result.Role });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
                return View();
            var RegisterPatientDTO = new RegisterPatientDto()
            {
                FullName = registerVM.FullName,
                Email = registerVM.Email,
                Password = registerVM.Password,
                PhoneNumber = registerVM.PhoneNumber,
                DateOfBirth = registerVM.DateOfBirth
            };
            var result = await _authService.RegisterPatientAsync(RegisterPatientDTO);
            if(!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(registerVM);
            }
            return RedirectToAction("Login");
        }
        [HttpGet] 
        public IActionResult AccessDenied() 
            => View();
    }
}
