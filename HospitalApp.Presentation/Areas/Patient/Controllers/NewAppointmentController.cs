using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HospitalApp.Presentation.Areas.Patient.ViewModels;
using System.Security.Claims;
using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.DTOs.Doctor;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;

namespace HospitalApp.Presentation.Areas.Patient.Controllers
{
    public class NewAppointmentController(
    ICityService cityService,
    IDistrictService districtService,
    IHospitalService hospitalService,
    IDepartmentService departmentService,
    IDoctorService doctorService,
    IAppointmentService appointmentService,
    IPatientRepository patientRepository) : PatientControllerBase("NewAppointment")
    {
        public async Task<IActionResult> Index()
        {
            var cities = await cityService.GetAllCitiesAsync();
            var departments = await departmentService.GetAllDepartmentsAsync();

            var vm = new NewAppointmentVM
            {
                Cities = cities.Results.Select(c => new SelectListItem(c.Name, c.Id.ToString())),
                Departments = departments.Results.Select(d => new SelectListItem(d.Name, d.Id.ToString()))
            };
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetDistricts(Guid cityId)
        {
            var result = await districtService.GetDistrictsByCityIdAsync(cityId);
            return Json(result.Results.Select(d => new { id = d.Id, name = d.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> GetHospitals(Guid cityId, Guid? districtId, Guid departmentId)
        {
            var result = await hospitalService.GetAllHospitalDtosAsync(districtId, cityId, departmentId);

            return Json(result.Results.Select(h => new { id = h.Id, name = h.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> SearchDoctors([FromQuery] DoctorSearchDto search)
        {
            var result = await doctorService.SearchDoctorsAsync(search);
            return Json(result.Results);
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(Guid doctorId, DateTime date)
        {
            var slots = await appointmentService.GetAvailableSlotsAsync(doctorId, date);
            return Json(slots.Select(s => s.ToString("yyyy-MM-ddTHH:mm")));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var patient = await patientRepository.GetByUserIdAsync(userId);
            if (patient is null)
                return Json(new { success = false, message = "Hasta kaydı bulunamadı." });

            dto.PatientId = patient.Id; // never trust a client-supplied PatientID — same reasoning as the Cancel ownership fix
            var result = await appointmentService.CreateAppointmentAsync(dto);
            return Json(new
            {
                success = result.IsSuccess,
                message = result.IsSuccess ? "Randevunuz oluşturuldu." : result.Errors.FirstOrDefault()
            });
        }
    }
}
