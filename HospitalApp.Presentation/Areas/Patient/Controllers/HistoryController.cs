using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.Services;
using HospitalApp.Presentation.Areas.Patient.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Patient.Controllers
{
    public class HistoryController(IPatientRepository patientRepository, IAppointmentService appointmentService) : PatientControllerBase("History")
    {
        public async Task<IActionResult> Index(bool all=false)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var patient = await patientRepository.GetByUserIdAsync(userId);
            if (patient is null)
            {
                ModelState.AddModelError(string.Empty, "Hasta kaydı bulunamadı.");
                return View(new HistoryVM());
            }
            var appointmentResult = all
                ? await appointmentService.GetPatientAppointmentDtosAsync(patient.Id)
                : await appointmentService.GetYearlyPatientAppointmentDtosAsync(patient.Id);
            HistoryVM historyVM;
            if (appointmentResult.IsSuccess) historyVM = new() { Appointments = appointmentResult.Results, Patient = new() { Name = patient.FullName }, ShowingAll = all };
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
