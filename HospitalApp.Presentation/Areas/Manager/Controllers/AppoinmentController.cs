using HospitalApp.Application.DTOs;
using HospitalApp.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using HospitalApp.Presentation.Common.Extensions;
using HospitalApp.Presentation.Areas.Manager.ViewModels.Appointment;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Application.DTOs.Appointment;

namespace HospitalApp.Presentation.Areas.Manager.Controllers
{
    public class AppointmentController(
    IAppointmentService appointmentService, IPatientService patientService,
    IDoctorService doctorService, IDoctorRepository doctorRepository) : AreaControllerBase("Appointments")
    {
        public async Task<IActionResult> Index()
        {
            ViewBag.StatusOptions = appointmentService.GetAllStatusOptions();
            return View(new AppointmentIndexVM { Appointments = (await appointmentService.GetAllAppointmentDtosAsync()).Results });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
            => Json((await patientService.GetAllPatientDtosAsync()).Results.Select(p => new { id = p.Id, name = p.Name }));

        [HttpGet]
        public async Task<IActionResult> GetDoctorsList()
            => Json((await doctorService.GetAllDoctorDtosAsync()).Results.Select(d => new { id = d.Id, name = d.Name, hospitalName = d.HospitalName }));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid patientId, Guid doctorId, DateTime date, int duration, string? notes)
        {
            var doctor = await doctorRepository.GetByIdAsync(doctorId);
            if (doctor is null) return Json(new { success = false, message = "Doktor bulunamadı." });

            var dto = new CreateAppointmentDto { PatientId = patientId, DoctorId = doctorId, DepartmentId = doctor.DepartmentId, HospitalId = doctor.HospitalId, Date = date, Duration = duration, Notes = notes };
            var result = await appointmentService.CreateAppointmentAsync(dto);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Randevu oluşturuldu." : result.Errors.FirstOrDefault() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(Guid id, AppointmentStatus status)
        {
            var result = await appointmentService.UpdateAppointmentStatusAsync(id, status);
            return Json(new { success = result.IsSuccess, message = result.IsSuccess ? "Durum güncellendi." : result.Errors.FirstOrDefault() });
        }

        [HttpGet] public IActionResult ByPerson() => View();

        [HttpGet]
        public async Task<IActionResult> GetAppointmentsForPerson(string type, Guid personId)
        {
            var result = type == "doctor"
                ? await appointmentService.GetDoctorAppointmentDtosAsync(personId)
                : await appointmentService.GetPatientAppointmentDtosAsync(personId);
            return Json(result.Results.Select(a => new { a.Id, a.PatientName, a.DoctorName, a.DepartmentName, a.HospitalName, date = a.Date.ToString("dd.MM.yyyy HH:mm"), status = a.Status.ToTurkish() }));
        }
    }
}
