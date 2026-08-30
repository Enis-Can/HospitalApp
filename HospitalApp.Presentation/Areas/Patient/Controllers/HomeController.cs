using HospitalApp.Application.DTOs;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Domain.Enums;
using HospitalApp.Infrastructure.Identity;
using HospitalApp.Presentation.Areas.Patient.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalApp.Presentation.Areas.Patient.Controllers
{
    public class HomeController(IAppointmentService appointmentService,IPatientRepository patientRepository) : PatientControllerBase("HomePage")
    {
        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var patient = await patientRepository.GetByUserIdAsync(userId);
            if(patient is null)
            {
                ModelState.AddModelError(string.Empty, "Hasta kaydı bulunamadı.");
                return View(new HomeVM());
            }
            var appointmentResult = await appointmentService.GetConfirmedPatientAppointmentDtosAsync(patient.Id);
            HomeVM homeVM;
            if (appointmentResult.IsSuccess) homeVM = new() { Appointments = appointmentResult.Results, Patient=new() { Name=patient.FullName } };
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
