using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.Areas.Doctor.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Doctor.Controllers
{
    public class HistoryController(IDoctorRepository doctorRepository, IAppointmentService appointmentService) : DoctorControllerBase("History")
    {
        public async Task<IActionResult> Index(bool all = false)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var doctor = await doctorRepository.GetByUserIdAsync(userId);
            if (doctor is null)
            {
                ModelState.AddModelError(string.Empty, "Doktor kaydı bulunamadı.");
                return View(new HistoryVM());
            }
            var appointmentResult = all
                ? await appointmentService.GetDoctorAppointmentDtosAsync(doctor.Id)
                : await appointmentService.GetYearlyDoctorAppointmentDtosAsync(doctor.Id);
            HistoryVM historyVM;
            if (appointmentResult.IsSuccess) historyVM = new() { Appointments = appointmentResult.Results, Doctor = new() { Name = doctor.FullName }, ShowingAll = all };
            else
            {
                historyVM = new();
                foreach (var error in appointmentResult.Errors)
                    ModelState.AddModelError(string.Empty, error);
            }
            return View(historyVM);
        }
    }
}
