using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Infrastructure.Repositories;
using HospitalApp.Presentation.Areas.Doctor.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Doctor.Controllers
{
    public class HomeController(IAppointmentService appointmentService, IDoctorRepository doctorRepository) : DoctorControllerBase("HomePage")
    {
        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var doctor = await doctorRepository.GetByUserIdAsync(userId);
            if (doctor is null)
            {
                ModelState.AddModelError(string.Empty, "Doktor kaydı bulunamadı.");
                return View(new HomeVM());
            }
            var appointmentResult = await appointmentService.GetDailyDoctorAppointmentDtosAsync(doctor.Id);
            HomeVM homeVM;
            if (appointmentResult.IsSuccess) homeVM = new() { Appointments = appointmentResult.Results, Doctor = new() { Name = doctor.FullName, Department = doctor.Department.Name } };
            else
            {
                homeVM = new();
                foreach (var error in appointmentResult.Errors)
                    ModelState.AddModelError(string.Empty, error);
            }
            return View(homeVM);
        }
    }
}
