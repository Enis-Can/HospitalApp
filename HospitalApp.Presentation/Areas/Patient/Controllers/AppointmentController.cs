using HospitalApp.Application.DTOs;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Presentation.Areas.Patient.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Patient.Controllers
{
    public class AppointmentController(IAppointmentService appointmentService, IPatientRepository patientRepository) : PatientControllerBase("")
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid appointmentId)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Randevu bulunamadı." });
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var patient = await patientRepository.GetByUserIdAsync(userId);
            if(patient == null)
                return Json(new { success = false, message = "Hasta kaydı bulunamadı." });
            var result = await appointmentService.CancelAppointmentAsync(appointmentId, patient.Id);
            return Json(new
            {
                success = result.IsSuccess,
                message = result.IsSuccess ? "Randevunuz iptal edildi." : result.Errors.FirstOrDefault()
            });
        }
    }
}
