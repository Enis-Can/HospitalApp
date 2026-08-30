using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class HomeController(
            IHospitalService hospitalService,
            IDoctorService doctorService,
            IPatientService patientService,
            IAppointmentService appointmentService,
            IManagerRepository managerRepository) : AreaControllerBase("HomePage")
    {
        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var manager = await managerRepository.GetByUserIdAsync(userId);

            var vm = new HomeIndexVM
            {
                ManagerName = manager?.FullName ?? "Yönetici",
                TotalHospitals = (await hospitalService.GetAllHospitalDtosAsync()).Results.Count(),
                TotalDoctors = (await doctorService.GetAllDoctorDtosAsync()).Results.Count(),
                TotalPatients = (await patientService.GetAllPatientDtosAsync()).Results.Count(),
                TodayAppointmentCount = 0
            };
            return View(vm);
        }
    }
}
